import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Tenant } from '../models/tenant';
import { TenantService } from '../services/tenant';
import { NotificationService } from '../services/notification-service';

// One roommate shown as a Material card (L10), like StudentCard in the course code.
// The card edits and deletes the roommate itself and tells the list with @Output events.
@Component({
  selector: 'app-tenant-card',
  imports: [MatCardModule, MatButtonModule, MatIconModule, CommonModule, FormsModule, MatFormFieldModule, MatInputModule],
  templateUrl: './tenant-card.html',
  styleUrl: './tenant-card.css'
})
export class TenantCard {
  constructor(private tenantService: TenantService, private notification: NotificationService) { }
  @Input() tenant!: Tenant;
  @Output() deleted = new EventEmitter<string>();
  @Output() updated = new EventEmitter<Tenant>();

  editing = false;
  editTenant!: Tenant;
  editError: string | null = null;

  startEdit(): void {
    // Edit a copy, so the card does not change before the API has saved it
    this.editTenant = { ...this.tenant };
    this.editError = null;
    this.editing = true;
  }

  cancelEdit(): void {
    this.editing = false;
  }

  saveTenant(form: NgForm): void {
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }
    // The household is not part of the form: you do not switch household (business rule)
    this.tenantService.updateTenant(this.editTenant).subscribe({
      next: () => {
        this.notification.showSuccess(`${this.editTenant.name} was updated`);
        this.editing = false;
        this.updated.emit(this.editTenant);
      },
      error: (err) => {
        this.editError = typeof err.error === 'string' ? err.error : 'Could not save the roommate.';
        console.error(err);
      }
    });
  }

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
