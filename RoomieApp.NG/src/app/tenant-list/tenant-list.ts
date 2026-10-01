import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { TenantCard } from '../tenant-card/tenant-card';
import { Tenant } from '../models/tenant';
import { TenantService } from '../services/tenant';

@Component({
  selector: 'app-tenant-list',
  imports: [TenantCard],
  templateUrl: './tenant-list.html',
  styleUrl: './tenant-list.css'
})
export class TenantList implements OnInit {
  private tenantService = inject(TenantService);
  private cdr = inject(ChangeDetectorRef);

  tenants: Tenant[] = [];
  loading = true;
  error: string | null = null;

  ngOnInit(): void {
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
}
