import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { from, concatMap } from 'rxjs';
import { ChoreCard } from '../chore-card/chore-card';
import { Chore, ChoreFrequency } from '../models/chore';
import { ChoreService } from '../services/chore';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { NotificationService } from '../services/notification-service';
import { Household } from '../models/household';
import { HouseholdService } from '../services/household';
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
  constructor(private choreService: ChoreService, private householdService: HouseholdService, private cdr: ChangeDetectorRef, private notification: NotificationService) { }

  chores: Chore[] = [];
  filteredChores: Chore[] = [];
  searchTerm: string = '';
  householdFilter: string = ''; // '' = all households
  households: Household[] = [];
  sortBy: string = 'description';
  sortDirection: 'asc' | 'desc' = 'asc';
  loading = true;
  error: string | null = null;

  showForm = false;
  formError: string | null = null;
  newChore: Chore = this.emptyChore();
  frequencies: ChoreFrequency[] = ['Daily', 'Weekly', 'Monthly', 'Yearly'];

  readonly minPoints = 1;
  readonly maxPoints = 5;

  // Points changed on screen but not saved yet, per chore id
  editedPoints: Record<string, number> = {};
  savingIds: Record<string, boolean> = {};
  savingAll = false;

  ngOnInit(): void {
    this.householdService.getHouseholds().subscribe({
      next: (households) => {
        this.households = households;
        this.cdr.markForCheck();
      },
      error: (err) => console.error(err)
    });
    this.load();
  }

  load(): void {
    this.choreService.getChores().subscribe({
      next: (chores) => {
        this.chores = chores;
        this.applyFiltersAndSort();
        this.editedPoints = {};
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.error = 'Could not load chores. Is the API running at http://localhost:5100?';
        this.loading = false;
        this.cdr.markForCheck();
        console.error(err);
      }
    });
  }

  // ---------- Add chore form ----------

  openForm(): void {
    this.newChore = this.emptyChore();
    this.newChore.choreId = this.nextId();
    this.newChore.householdId = this.householdFilter || (this.households.length ? this.households[0].householdId : '');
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
        this.cdr.markForCheck();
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
        this.cdr.markForCheck();
      },
      error: (err) => {
        delete this.savingIds[chore.choreId];
        this.cdr.markForCheck();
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

  // ---------- Search and sort (L10) ----------

  applyFiltersAndSort(): void {
    const term = this.searchTerm.toLowerCase();
    const result = this.chores.filter(chore =>
      (this.householdFilter === '' || chore.householdId === this.householdFilter) &&
      (chore.description.toLowerCase().includes(term) ||
       chore.roomName.toLowerCase().includes(term))
    );
    result.sort((a, b) => {
      let aVal: any = a[this.sortBy as keyof Chore];
      let bVal: any = b[this.sortBy as keyof Chore];

      if (typeof aVal === 'string') {
        aVal = aVal.toLowerCase();
        bVal = bVal.toLowerCase();
      }

      if (aVal < bVal) return this.sortDirection === 'asc' ? -1 : 1;
      if (aVal > bVal) return this.sortDirection === 'asc' ? 1 : -1;
      return 0;
    });
    this.filteredChores = result;
  }

  toggleSortDirection(): void {
    this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
    this.applyFiltersAndSort();
  }

  // Called by the card's @Output when a chore has been deleted
  onChoreDeleted(deletedId: string): void {
    this.chores = this.chores.filter(chore => chore.choreId !== deletedId);
    delete this.editedPoints[deletedId];
    this.applyFiltersAndSort();
    this.cdr.markForCheck();
  }

  private nextId(): string {
    const numbers = this.chores.map(c => parseInt(c.choreId.replace(/\D/g, ''), 10) || 0);
    const next = (numbers.length ? Math.max(...numbers) : 0) + 1;
    return 'C' + String(next).padStart(3, '0');
  }

  private emptyChore(): Chore {
    return { choreId: '', description: '', roomName: '', frequency: 'Weekly', points: 1, householdId: '' };
  }
}