import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Schedule } from '../models/schedule';
import { Tenant } from '../models/tenant';
import { Chore } from '../models/chore';
import { ScheduleService } from '../services/schedule';
import { TenantService } from '../services/tenant';
import { ChoreService } from '../services/chore';

@Component({
  selector: 'app-schedule-list',
  imports: [FormsModule],
  templateUrl: './schedule-list.html',
  styleUrl: './schedule-list.css'
})
export class ScheduleList implements OnInit {
  private scheduleService = inject(ScheduleService);
  private tenantService = inject(TenantService);
  private choreService = inject(ChoreService);
  private cdr = inject(ChangeDetectorRef);

  schedules: Schedule[] = [];
  tenants: Tenant[] = [];
  chores: Chore[] = [];
  tenantNames: Record<string, string> = {};
  choreNames: Record<string, string> = {};
  loading = true;
  error: string | null = null;

  // null = "All", otherwise the chosen roommate's id
  selectedTenantId: string | null = null;

  showForm = false;
  formError: string | null = null;
  newSchedule: Schedule = this.emptySchedule();

  ngOnInit(): void {
    this.tenantService.getTenants().subscribe({
      next: (tenants) => {
        this.tenants = tenants;
        tenants.forEach(t => this.tenantNames[t.tenantId] = t.name);
        this.cdr.detectChanges();
      },
      error: (err) => console.error(err)
    });

    this.choreService.getChores().subscribe({
      next: (chores) => {
        this.chores = chores;
        chores.forEach(c => this.choreNames[c.choreId] = c.description);
        this.cdr.detectChanges();
      },
      error: (err) => console.error(err)
    });

    this.load();
  }

  // The schedules shown on the page, filtered by the selected tab
  get filteredSchedules(): Schedule[] {
    if (!this.selectedTenantId) {
      return this.schedules;
    }
    return this.schedules.filter(s => s.tenantId === this.selectedTenantId);
  }

  selectTenant(tenantId: string | null): void {
    this.selectedTenantId = tenantId;
  }

  countFor(tenantId: string): number {
    return this.schedules.filter(s => s.tenantId === tenantId).length;
  }

  load(): void {
    this.loading = true;
    this.scheduleService.getSchedules().subscribe({
      next: (schedules) => {
        this.schedules = schedules;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Could not load the schedule. Is the API running at http://localhost:5100?';
        this.loading = false;
        this.cdr.detectChanges();
        console.error(err);
      }
    });
  }

  complete(schedule: Schedule): void {
    this.scheduleService.markAsCompleted(schedule.scheduleId).subscribe({
      next: () => this.load(),
      error: (err) => console.error(err)
    });
  }

  openForm(): void {
    this.newSchedule = this.emptySchedule();
    this.newSchedule.scheduleId = this.nextId();
    // If a roommate tab is selected, pre-fill that roommate in the form
    this.newSchedule.tenantId = this.selectedTenantId;
    this.formError = null;
    this.showForm = true;
  }

  addSchedule(): void {
    if (!this.newSchedule.tenantId || !this.newSchedule.choreId || !this.newSchedule.dueDate) {
      this.formError = 'Please choose a roommate, a chore and a due date.';
      return;
    }
    this.scheduleService.createSchedule(this.newSchedule).subscribe({
      next: () => {
        this.showForm = false;
        this.load();
      },
      error: (err) => {
        this.formError = typeof err.error === 'string' ? err.error : 'Could not save the assignment.';
        this.cdr.detectChanges();
        console.error(err);
      }
    });
  }

  private nextId(): string {
    const numbers = this.schedules.map(s => parseInt(s.scheduleId.replace(/\D/g, ''), 10) || 0);
    const next = (numbers.length ? Math.max(...numbers) : 0) + 1;
    return 'S' + String(next).padStart(3, '0');
  }

  private emptySchedule(): Schedule {
    return { scheduleId: '', tenantId: null, choreId: null, dueDate: '', status: 'Pending' };
  }
}