import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { from, concatMap } from 'rxjs';
import { Schedule } from '../models/schedule';
import { Tenant } from '../models/tenant';
import { Chore } from '../models/chore';
import { ScheduleService } from '../services/schedule';
import { TenantService } from '../services/tenant';
import { ChoreService } from '../services/chore';
import { ScheduleCalendar } from '../schedule-calendar/schedule-calendar';

interface PlannedTask {
  tenantId: string;
  choreId: string;
  dueDate: string;
  points: number;
}
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { NotificationService } from '../services/notification-service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'app-schedule-list',
  imports: [FormsModule, ScheduleCalendar, MatButtonModule, MatIconModule, MatFormFieldModule, MatInputModule, MatSelectModule],
  templateUrl: './schedule-list.html',
  styleUrl: './schedule-list.css'
})
export class ScheduleList implements OnInit {
  constructor(private scheduleService: ScheduleService, private tenantService: TenantService, private choreService: ChoreService, private cdr: ChangeDetectorRef, private notification: NotificationService) { }

  schedules: Schedule[] = [];
  tenants: Tenant[] = [];
  chores: Chore[] = [];
  tenantNames: Record<string, string> = {};
  choreNames: Record<string, string> = {};
  loading = true;
  error: string | null = null;

  // Tabs: null = "All", otherwise the chosen roommate's id
  selectedTenantId: string | null = null;

  // Show the schedule as cards or as a calendar
  viewMode: 'cards' | 'calendar' = 'cards';

  // Manual "Assign chore" form
  showForm = false;
  formError: string | null = null;
  newSchedule: Schedule = this.emptySchedule();

  // Monthly generator
  showGenerator = false;
  preview: PlannedTask[] = [];
  generatorError: string | null = null;
  saving = false;

  ngOnInit(): void {
    this.tenantService.getTenants().subscribe({
      next: (tenants) => {
        this.tenants = tenants;
        tenants.forEach(t => this.tenantNames[t.tenantId] = t.name);
        this.cdr.markForCheck();
      },
      error: (err) => console.error(err)
    });

    this.choreService.getChores().subscribe({
      next: (chores) => {
        this.chores = chores;
        chores.forEach(c => this.choreNames[c.choreId] = c.description);
        this.cdr.markForCheck();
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
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.error = 'Could not load the schedule. Is the API running at http://localhost:5100?';
        this.loading = false;
        this.cdr.markForCheck();
        console.error(err);
      }
    });
  }

  // Chores the chosen roommate can get: only chores from their own household
  choresForTenant(tenantId: string | null): Chore[] {
    const tenant = this.tenants.find(t => t.tenantId === tenantId);
    return tenant ? this.chores.filter(c => c.householdId === tenant.householdId) : [];
  }

  // ---------- Tabs ----------

  get filteredSchedules(): Schedule[] {
    if (!this.selectedTenantId) {
      return this.schedules;
    }
    return this.schedules.filter(s => s.tenantId === this.selectedTenantId);
  }

  selectTenant(tenantId: string | null): void {
    this.selectedTenantId = tenantId;
  }

  // A task whose roommate or chore was deleted has null here (on delete set null)
  tenantLabel(tenantId: string | null): string {
    return tenantId ? (this.tenantNames[tenantId] ?? tenantId) : 'Unassigned';
  }

  choreLabel(choreId: string | null): string {
    return choreId ? (this.choreNames[choreId] ?? choreId) : 'Deleted chore';
  }

  countFor(tenantId: string): number {
    return this.schedules.filter(s => s.tenantId === tenantId).length;
  }

  complete(schedule: Schedule): void {
    this.scheduleService.markAsCompleted(schedule.scheduleId).subscribe({
      next: () => {
        this.notification.showSuccess('Marked as complete');
        this.load();
      },
      error: (err) => {
        this.notification.showError('Could not mark the chore as complete');
        console.error(err);
      }
    });
  }

  // ---------- Manual assign form ----------

  openForm(): void {
    this.showGenerator = false;
    this.newSchedule = this.emptySchedule();
    this.newSchedule.scheduleId = 'S' + String(this.highestIdNumber() + 1).padStart(3, '0');
    this.newSchedule.tenantId = this.selectedTenantId;
    this.formError = null;
    this.showForm = true;
  }

  addSchedule(form: NgForm): void {
    // The rules are in the template; here we only check the result
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }
    this.scheduleService.createSchedule(this.newSchedule).subscribe({
      next: () => {
        this.notification.showSuccess('Chore assigned successfully!');
        this.showForm = false;
        this.load();
      },
      error: (err) => {
        this.formError = typeof err.error === 'string' ? err.error : 'Could not save the assignment.';
        this.cdr.markForCheck();
        console.error(err);
      }
    });
  }

  // ---------- Monthly generator ----------

  openGenerator(): void {
    this.showForm = false;
    this.showGenerator = true;
    this.generate();
  }

  // Builds next month's plan week by week, based on each chore's frequency,
  // and divides the chores so everyone ends up with (almost) the same points
  generate(): void {
    this.generatorError = null;
    if (!this.tenants.length || !this.chores.length) {
      this.preview = [];
      this.generatorError = 'You need at least one roommate and one chore.';
      return;
    }

    const totals: Record<string, number> = {};
    this.tenants.forEach(t => totals[t.tenantId] = 0);
    const lastHolder: Record<string, string> = {};
    const plan: PlannedTask[] = [];
    const weeks = this.weekDates();

    // Each household is planned on its own: its chores are only shared between its own roommates
    const householdIds = [...new Set(this.tenants.map(t => t.householdId))];
    for (const householdId of householdIds) {
      const tenants = this.tenants.filter(t => t.householdId === householdId);
      const chores = this.chores.filter(c => c.householdId === householdId);

      weeks.forEach((dueDate, i) => {
        const isLastWeek = i === weeks.length - 1;

        // Weekly and daily chores every week, monthly chores only in the last week
        const dueThisWeek = chores.filter(c =>
          c.frequency === 'Weekly' ||
          c.frequency === 'Daily' ||
          (c.frequency === 'Monthly' && isLastWeek)
        );

        // Shuffle first, then sort by points (biggest first). Equal points stay in random order.
        const roundChores = this.shuffle([...dueThisWeek])
          .sort((a, b) => (b.points ?? 1) - (a.points ?? 1));

        for (const chore of roundChores) {
          const points = chore.points ?? 1;
          // The roommate with the fewest points gets the chore (random if tied)
          const candidates = this.shuffle([...tenants])
            .sort((a, b) => totals[a.tenantId] - totals[b.tenantId]);

          let chosen = candidates[0];
          // Rotate: avoid giving the same person the same chore two weeks in a row, if it stays fair
          if (candidates.length > 1
              && chosen.tenantId === lastHolder[chore.choreId]
              && totals[candidates[1].tenantId] - totals[chosen.tenantId] < points) {
            chosen = candidates[1];
          }

          totals[chosen.tenantId] += points;
          lastHolder[chore.choreId] = chosen.tenantId;
          plan.push({ tenantId: chosen.tenantId, choreId: chore.choreId, dueDate, points });
        }
      });
    }

    this.preview = plan;
    if (!plan.length) {
      this.generatorError = 'No weekly, daily or monthly chores to plan.';
    }
  }

  // Preview grouped per roommate
  get previewByTenant(): { tenant: Tenant; total: number; tasks: PlannedTask[] }[] {
    return this.tenants.map(tenant => {
      const tasks = this.preview
        .filter(p => p.tenantId === tenant.tenantId)
        .sort((a, b) => a.dueDate.localeCompare(b.dueDate));
      return { tenant, total: tasks.reduce((sum, t) => sum + t.points, 0), tasks };
    });
  }

  get nextMonthLabel(): string {
    const { year, month } = this.nextMonth();
    return new Date(year, month, 1).toLocaleString('en-GB', { month: 'long', year: 'numeric' });
  }

  // How many assignments already exist next month (to warn about duplicates)
  get existingNextMonth(): number {
    const { year, month } = this.nextMonth();
    const prefix = `${year}-${String(month + 1).padStart(2, '0')}`;
    return this.schedules.filter(s => s.dueDate.startsWith(prefix)).length;
  }

  saveGenerated(): void {
    if (!this.preview.length) {
      return;
    }
    this.saving = true;
    let next = this.highestIdNumber() + 1;
    const items: Schedule[] = this.preview.map(p => ({
      scheduleId: 'S' + String(next++).padStart(3, '0'),
      tenantId: p.tenantId,
      choreId: p.choreId,
      dueDate: p.dueDate,
      status: 'Pending'
    }));

    // Save one at a time, in order
    from(items).pipe(concatMap(s => this.scheduleService.createSchedule(s))).subscribe({
      error: (err) => {
        this.generatorError = 'Something went wrong while saving. Some chores may have been saved.';
        this.saving = false;
        this.load();
        console.error(err);
      },
      complete: () => {
        this.saving = false;
        this.notification.showSuccess(`Plan for ${this.nextMonthLabel} saved`);
        this.showGenerator = false;
        this.preview = [];
        this.load();
      }
    });
  }

  // The four weekly due dates next month: the 7th, 14th, 21st and 28th
  private weekDates(): string[] {
    const { year, month } = this.nextMonth();
    const mm = String(month + 1).padStart(2, '0');
    return [7, 14, 21, 28].map(day => `${year}-${mm}-${String(day).padStart(2, '0')}`);
  }

  private nextMonth(): { year: number; month: number } {
    const now = new Date();
    const d = new Date(now.getFullYear(), now.getMonth() + 1, 1);
    return { year: d.getFullYear(), month: d.getMonth() };
  }

  private shuffle<T>(list: T[]): T[] {
    for (let i = list.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [list[i], list[j]] = [list[j], list[i]];
    }
    return list;
  }

  private highestIdNumber(): number {
    const numbers = this.schedules.map(s => parseInt(s.scheduleId.replace(/\D/g, ''), 10) || 0);
    return numbers.length ? Math.max(...numbers) : 0;
  }

  private emptySchedule(): Schedule {
    return { scheduleId: '', tenantId: null, choreId: null, dueDate: '', status: 'Pending' };
  }
}