import { Component, Input } from '@angular/core';
import { Tenant } from '../models/tenant';

@Component({
  selector: 'app-tenant-card',
  imports: [],
  templateUrl: './tenant-card.html',
  styleUrl: './tenant-card.css'
})
export class TenantCard {
  @Input() tenant!: Tenant;
}
