import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { TenantCard } from '../tenant-card/tenant-card';
import { Tenant } from '../models/tenant';
import { TenantService } from '../services/tenant';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { NotificationService } from '../services/notification-service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

@Component({
  selector: 'app-tenant-list',
  imports: [TenantCard, FormsModule, MatButtonModule, MatIconModule, MatFormFieldModule, MatInputModule],
  templateUrl: './tenant-list.html',
  styleUrl: './tenant-list.css'
})
export class TenantList implements OnInit {
  private tenantService = inject(TenantService);
  private cdr = inject(ChangeDetectorRef);
  private notification = inject(NotificationService);

  tenants: Tenant[] = [];
  loading = true;
  error: string | null = null;

  showForm = false;
  formError: string | null = null;
  newTenant: Tenant = this.emptyTenant();

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.tenantService.getTenants().subscribe({
      next: (tenants) => {
        this.tenants = tenants;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Could not load tenants. Is the API running at http://localhost:5100?';
        this.loading = false;
        this.cdr.detectChanges();
        console.error(err);
      }
    });
  }

  openForm(): void {
    this.newTenant = this.emptyTenant();
    this.newTenant.tenantId = this.nextId();
    this.formError = null;
    this.showForm = true;
  }

  addTenant(form: NgForm): void {
    // The rules are in the template; here we only check the result.
    // markAllAsTouched() makes every field show its error message.
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }
    this.tenantService.createTenant(this.newTenant).subscribe({
      next: () => {
        this.notification.showSuccess('Roommate added successfully!');
        this.showForm = false;
        this.load();
      },
      error: (err) => {
        this.formError = typeof err.error === 'string' ? err.error : 'Could not save the roommate.';
        this.cdr.detectChanges();
        console.error(err);
      }
    });
  }

  deleteTenant(tenant: Tenant): void {
    // The database uses 'on delete set null', so their tasks stay in the schedule as 'Unassigned'
    if (!confirm(`Delete ${tenant.name}? Their chores in the schedule will be kept as "Unassigned". This cannot be undone.`)) {
      return;
    }
    this.tenantService.deleteTenant(tenant.tenantId).subscribe({
      next: () => {
        this.notification.showSuccess(`${tenant.name} was deleted`);
        this.load();
      },
      error: (err) => {
        this.notification.showError(`Could not delete ${tenant.name}`);
        console.error(err);
      }
    });
  }

  private nextId(): string {
    const numbers = this.tenants.map(t => parseInt(t.tenantId.replace(/\D/g, ''), 10) || 0);
    const next = (numbers.length ? Math.max(...numbers) : 0) + 1;
    return 'T' + String(next).padStart(3, '0');
  }

  private emptyTenant(): Tenant {
    return { tenantId: '', name: '', email: '', moveInDate: '' };
  }
}