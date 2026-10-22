import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { Schedule } from '../models/schedule';
import { ScheduleService } from '../services/schedule';
import { TenantService } from '../services/tenant';
import { ChoreService } from '../services/chore';

@Component({
  selector: 'app-schedule-list',
  imports: [],
  templateUrl: './schedule-list.html',
  styleUrl: './schedule-list.css'
})
export class ScheduleList implements OnInit {
  private scheduleService = inject(ScheduleService);
  private tenantService = inject(TenantService);
  private choreService = inject(ChoreService);
  private cdr = inject(ChangeDetectorRef);

  schedules: Schedule[] = [];
  tenantNames: Record<string, string> = {};
  choreNames: Record<string, string> = {};
  loading = true;
  error: string | null = null;

  ngOnInit(): void {
    this.tenantService.getTenants().subscribe({
      next: (tenants) => {
        tenants.forEach(t => this.tenantNames[t.tenantId] = t.name);
        this.cdr.detectChanges();
      },
      error: (err) => console.error(err)
    });

    this.choreService.getChores().subscribe({
      next: (chores) => {
        chores.forEach(c => this.choreNames[c.choreId] = c.description);
        this.cdr.detectChanges();
      },
      error: (err) => console.error(err)
    });

    this.load();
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
}