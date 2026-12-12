import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { TenantCard } from '../tenant-card/tenant-card';
import { Tenant } from '../models/tenant';
import { TenantService } from '../services/tenant';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { NotificationService } from '../services/notification-service';
import { Household } from '../models/household';
import { HouseholdService } from '../services/household';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'app-tenant-list',
  imports: [TenantCard, FormsModule, MatButtonModule, MatIconModule, MatFormFieldModule, MatInputModule, MatSelectModule],
  templateUrl: './tenant-list.html',
  styleUrl: './tenant-list.css'
})
export class TenantList implements OnInit {
  constructor(private tenantService: TenantService, private householdService: HouseholdService, private cdr: ChangeDetectorRef, private notification: NotificationService) { }

  tenants: Tenant[] = [];
  filteredTenants: Tenant[] = [];
  searchTerm: string = '';
  householdFilter: string = ''; // '' = all households
  households: Household[] = [];
  sortBy: string = 'name';
  sortDirection: 'asc' | 'desc' = 'asc';
  loading = true;
  error: string | null = null;

  showForm = false;
  formError: string | null = null;
  newTenant: Tenant = this.emptyTenant();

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
    this.tenantService.getTenants().subscribe({
      next: (tenants) => {
        this.tenants = tenants;
        this.applyFiltersAndSort();
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.error = 'Could not load tenants. Is the API running at http://localhost:5100?';
        this.loading = false;
        this.cdr.markForCheck();
        console.error(err);
      }
    });
  }

  openForm(): void {
    this.newTenant = this.emptyTenant();
    this.newTenant.householdId = this.householdFilter || (this.households.length ? this.households[0].householdId : '');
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
        this.cdr.markForCheck();
        console.error(err);
      }
    });
  }

  // ---------- Search and sort (L10) ----------

  applyFiltersAndSort(): void {
    const term = this.searchTerm.toLowerCase();
    const result = this.tenants.filter(tenant =>
      (this.householdFilter === '' || tenant.householdId === this.householdFilter) &&
      (tenant.name.toLowerCase().includes(term) ||
       tenant.email.toLowerCase().includes(term))
    );
    result.sort((a, b) => {
      let aVal: any = a[this.sortBy as keyof Tenant];
      let bVal: any = b[this.sortBy as keyof Tenant];

      if (typeof aVal === 'string') {
        aVal = aVal.toLowerCase();
        bVal = bVal.toLowerCase();
      }

      if (aVal < bVal) return this.sortDirection === 'asc' ? -1 : 1;
      if (aVal > bVal) return this.sortDirection === 'asc' ? 1 : -1;
      return 0;
    });
    this.filteredTenants = result;
  }

  toggleSortDirection(): void {
    this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
    this.applyFiltersAndSort();
  }

  // Called by the card's @Output when a roommate has been deleted
  onTenantDeleted(deletedId: string): void {
    this.tenants = this.tenants.filter(tenant => tenant.tenantId !== deletedId);
    this.applyFiltersAndSort();
    this.cdr.markForCheck();
  }

  // Called by the card's @Output when a roommate has been updated
  onTenantUpdated(updatedTenant: Tenant): void {
    this.tenants = this.tenants.map(tenant => tenant.tenantId === updatedTenant.tenantId ? updatedTenant : tenant);
    this.applyFiltersAndSort();
    this.cdr.markForCheck();
  }

  private emptyTenant(): Tenant {
    return { tenantId: '', householdId: '', name: '', email: '', moveInDate: '' };
  }
}