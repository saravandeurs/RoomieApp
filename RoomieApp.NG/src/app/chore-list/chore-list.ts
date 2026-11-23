import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { from, concatMap } from 'rxjs';
import { ChoreCard } from '../chore-card/chore-card';
import { Chore, ChoreFrequency } from '../models/chore';
import { ChoreService } from '../services/chore';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { NotificationService } from '../services/notification-service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'app-chore-list',
  imports: [ChoreCard, FormsModule, MatButtonModule, MatIconModule, MatFormFieldModule, MatInputModule, MatSelectModule],
  templateUrl: './chore-list.html',
  styleUrl: './chore-list.css'
})
export class ChoreList implements OnInit {
  private choreService = inject(ChoreService);
  private cdr = inject(ChangeDetectorRef);
  private notification = inject(NotificationService);

  chores: Chore[] = [];
  loading = true;
  error: string | null = null;

  showForm = false;
  formError: string | null = null;
  newChore: Chore = this.emptyChore();
  frequencies: ChoreFrequency[] = ['Daily', 'Weekly', 'Monthly', 'Yearly'];

  readonly minPoints = 1;
  readonly maxPoints = 10;

  // Points changed on screen but not saved yet, per chore id
  editedPoints: Record<string, number> = {};
  savingIds: Record<string, boolean> = {};
  savingAll = false;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.choreService.getChores().subscribe({
      next: (chores) => {
        this.chores = chores;
        this.editedPoints = {};
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Could not load chores. Is the API running at http://localhost:5100?';
        this.loading = false;
        this.cdr.detectChanges();
        console.error(err);
      }
    });
  }

  // ---------- Add chore form ----------

  openForm(): void {
    this.newChore = this.emptyChore();
    this.newChore.choreId = this.nextId();
    this.formError = null;
    this.showForm = true;
  }

  addChore(form: NgForm): void {
    // The rules are in the template; here we only check the result
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }
    this.choreService.createChore(this.newChore).subscribe({
      next: () => {
        this.notification.showSuccess('Chore added successfully!');
        this.showForm = false;
        this.load();
      },
      error: (err) => {
        this.formError = typeof err.error === 'string' ? err.error : 'Could not save the chore.';
        this.cdr.detectChanges();
        console.error(err);
      }
    });
  }

  // ---------- Editing points ----------

  // The points shown on screen: the edited value if there is one, otherwise the saved value
  pointsOf(chore: Chore): number {
    return this.editedPoints[chore.choreId] ?? chore.points;
  }

  // True if the points on screen differ from what is saved
  isChanged(chore: Chore): boolean {
    const edited = this.editedPoints[chore.choreId];
    return edited !== undefined && edited !== chore.points;
  }

  get changedCount(): number {
    return this.chores.filter(c => this.isChanged(c)).length;
  }

  // Changes the points on screen only. Nothing is saved until "Save" is clicked.
  changePoints(chore: Chore, delta: number): void {
    const newPoints = this.pointsOf(chore) + delta;
    if (newPoints < this.minPoints || newPoints > this.maxPoints) {
      return;
    }
    if (newPoints === chore.points) {
      delete this.editedPoints[chore.choreId];
    } else {
      this.editedPoints[chore.choreId] = newPoints;
    }
  }

  savePoints(chore: Chore): void {
    const newPoints = this.editedPoints[chore.choreId];
    if (newPoints === undefined) {
      return;
    }
    this.savingIds[chore.choreId] = true;
    this.choreService.updateChore({ ...chore, points: newPoints }).subscribe({
      next: () => {
        chore.points = newPoints;
        delete this.editedPoints[chore.choreId];
        delete this.savingIds[chore.choreId];
        this.notification.showSuccess('Points saved');
        this.cdr.detectChanges();
      },
      error: (err) => {
        delete this.savingIds[chore.choreId];
        this.cdr.detectChanges();
        this.notification.showError(`Could not save the points for "${chore.description}"`);
        console.error(err);
      }
    });
  }

  // Saves every changed chore, one at a time
  saveAll(): void {
    const changed = this.chores.filter(c => this.isChanged(c));
    if (!changed.length) {
      return;
    }
    this.savingAll = true;
    from(changed).pipe(
      concatMap(c => this.choreService.updateChore({ ...c, points: this.editedPoints[c.choreId] }))
    ).subscribe({
      error: (err) => {
        this.savingAll = false;
        this.notification.showError('Something went wrong. Some points may not have been saved.');
        console.error(err);
        this.load();
      },
      complete: () => {
        this.savingAll = false;
        this.notification.showSuccess('All points saved');
        this.load();
      }
    });
  }

  // ---------- Delete ----------

  deleteChore(chore: Chore): void {
    // The database uses 'on delete set null', so its tasks stay in the schedule as 'Deleted chore'
    if (!confirm(`Delete "${chore.description}"? Tasks for this chore stay in the schedule, shown as "Deleted chore". This cannot be undone.`)) {
      return;
    }
    this.choreService.deleteChore(chore.choreId).subscribe({
      next: () => {
        this.notification.showSuccess(`"${chore.description}" was deleted`);
        this.load();
      },
      error: (err) => {
        this.notification.showError(`Could not delete "${chore.description}"`);
        console.error(err);
      }
    });
  }

  private nextId(): string {
    const numbers = this.chores.map(c => parseInt(c.choreId.replace(/\D/g, ''), 10) || 0);
    const next = (numbers.length ? Math.max(...numbers) : 0) + 1;
    return 'C' + String(next).padStart(3, '0');
  }

  private emptyChore(): Chore {
    return { choreId: '', description: '', roomName: '', frequency: 'Weekly', points: 1 };
  }
}