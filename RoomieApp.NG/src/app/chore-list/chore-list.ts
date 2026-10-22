import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ChoreCard } from '../chore-card/chore-card';
import { Chore, ChoreFrequency } from '../models/chore';
import { ChoreService } from '../services/chore';

@Component({
  selector: 'app-chore-list',
  imports: [ChoreCard, FormsModule],
  templateUrl: './chore-list.html',
  styleUrl: './chore-list.css'
})
export class ChoreList implements OnInit {
  private choreService = inject(ChoreService);
  private cdr = inject(ChangeDetectorRef);

  chores: Chore[] = [];
  loading = true;
  error: string | null = null;

  showForm = false;
  formError: string | null = null;
  newChore: Chore = this.emptyChore();
  frequencies: ChoreFrequency[] = ['Daily', 'Weekly', 'Monthly', 'Yearly'];

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.choreService.getChores().subscribe({
      next: (chores) => {
        this.chores = chores;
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

  openForm(): void {
    this.newChore = this.emptyChore();
    this.newChore.choreId = this.nextId();
    this.formError = null;
    this.showForm = true;
  }

  addChore(): void {
    if (!this.newChore.description || !this.newChore.roomName) {
      this.formError = 'Please fill in all fields.';
      return;
    }
    this.choreService.createChore(this.newChore).subscribe({
      next: () => {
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

  deleteChore(chore: Chore): void {
    if (!confirm(`Delete "${chore.description}"? This cannot be undone.`)) {
      return;
    }
    this.choreService.deleteChore(chore.choreId).subscribe({
      next: () => this.load(),
      error: (err) => {
        alert('Could not delete this chore. It is probably still assigned to someone in the schedule. Remove those assignments first.');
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
    return { choreId: '', description: '', roomName: '', frequency: 'Weekly' };
  }
}