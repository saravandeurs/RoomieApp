import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { Chore } from '../models/chore';
import { ChoreService } from '../services/chore';
import { NotificationService } from '../services/notification-service';

// One chore shown as a Material card (L10), like StudentCard in the course code.
// The card deletes the chore itself and tells the list with an @Output event.
@Component({
  selector: 'app-chore-card',
  imports: [MatCardModule, MatButtonModule, MatIconModule, CommonModule],
  templateUrl: './chore-card.html',
  styleUrl: './chore-card.css'
})
export class ChoreCard {
  constructor(private choreService: ChoreService, private notification: NotificationService) { }
  @Input() chore!: Chore;
  @Output() deleted = new EventEmitter<string>();

  deleteChore(): void {
    // The database uses 'on delete set null', so its chores stay in the schedule as 'Deleted chore'
    if (confirm(`Delete "${this.chore.description}"? Tasks for this chore stay in the schedule, shown as "Deleted chore". This cannot be undone.`)) {
      this.choreService.deleteChore(this.chore.choreId).subscribe({
        next: () => {
          this.notification.showSuccess(`"${this.chore.description}" was deleted`);
          this.deleted.emit(this.chore.choreId);
        },
        error: (err) => {
          this.notification.showError(`Could not delete "${this.chore.description}"`);
          console.error(err);
        }
      });
    }
  }
}
