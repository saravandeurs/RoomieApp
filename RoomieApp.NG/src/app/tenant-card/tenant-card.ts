import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { Tenant } from '../models/tenant';
import { TenantService } from '../services/tenant';
import { NotificationService } from '../services/notification-service';

// One roommate shown as a Material card (L10), like StudentCard in the course code.
// The card deletes the roommate itself and tells the list with an @Output event.
@Component({
  selector: 'app-tenant-card',
  imports: [MatCardModule, MatButtonModule, MatIconModule, CommonModule],
  templateUrl: './tenant-card.html',
  styleUrl: './tenant-card.css'
})
export class TenantCard {
  constructor(private tenantService: TenantService, private notification: NotificationService) { }
  @Input() tenant!: Tenant;
  @Output() deleted = new EventEmitter<string>();

  deleteTenant(): void {
    // The database uses 'on delete set null', so their chores stay in the schedule as 'Unassigned'
    if (confirm(`Delete ${this.tenant.name}? Their chores in the schedule will be kept as "Unassigned". This cannot be undone.`)) {
      this.tenantService.deleteTenant(this.tenant.tenantId).subscribe({
        next: () => {
          this.notification.showSuccess(`${this.tenant.name} was deleted`);
          this.deleted.emit(this.tenant.tenantId);
        },
        error: (err) => {
          this.notification.showError(`Could not delete ${this.tenant.name}`);
          console.error(err);
        }
      });
    }
  }
}
