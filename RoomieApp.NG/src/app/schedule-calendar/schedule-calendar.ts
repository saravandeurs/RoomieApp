import { Component, Input } from '@angular/core';
import { Schedule } from '../models/schedule';

interface CalendarDay {
  date: string;
  day: number;
  inMonth: boolean;
  isToday: boolean;
  items: Schedule[];
}

@Component({
  selector: 'app-schedule-calendar',
  imports: [],
  templateUrl: './schedule-calendar.html',
  styleUrl: './schedule-calendar.css'
})
export class ScheduleCalendar {
  // Data passed in from the Schedule page (parent component)
  @Input() schedules: Schedule[] = [];
  @Input() tenantNames: Record<string, string> = {};
  @Input() choreNames: Record<string, string> = {};

  year = new Date().getFullYear();
  month = new Date().getMonth(); // 0 = January
  readonly weekdays = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];

  get label(): string {
    return new Date(this.year, this.month, 1).toLocaleString('en-GB', { month: 'long', year: 'numeric' });
  }

  previous(): void {
    if (this.month === 0) {
      this.month = 11;
      this.year--;
    } else {
      this.month--;
    }
  }

  next(): void {
    if (this.month === 11) {
      this.month = 0;
      this.year++;
    } else {
      this.month++;
    }
  }

  goToToday(): void {
    const now = new Date();
    this.year = now.getFullYear();
    this.month = now.getMonth();
  }

  // Builds the month as weeks of 7 days, starting on Monday
  get weeks(): CalendarDay[][] {
    const first = new Date(this.year, this.month, 1);
    const offset = (first.getDay() + 6) % 7; // how many days before the 1st to show (Monday = 0)
    const todayStr = this.format(new Date());
    const weeks: CalendarDay[][] = [];

    for (let w = 0; w < 6; w++) {
      const week: CalendarDay[] = [];
      for (let d = 0; d < 7; d++) {
        const date = new Date(this.year, this.month, 1 - offset + w * 7 + d);
        const dateStr = this.format(date);
        week.push({
          date: dateStr,
          day: date.getDate(),
          inMonth: date.getMonth() === this.month,
          isToday: dateStr === todayStr,
          items: this.schedules.filter(s => s.dueDate === dateStr)
        });
      }
      // Only keep weeks that contain at least one day of this month
      if (week.some(day => day.inMonth)) {
        weeks.push(week);
      }
    }
    return weeks;
  }

  firstName(tenantId: string | null): string {
    if (!tenantId) {
      return 'Unassigned';
    }
    const name = this.tenantNames[tenantId] ?? '';
    return name.split(' ')[0] || tenantId;
  }

  choreLabel(choreId: string | null): string {
    return choreId ? (this.choreNames[choreId] ?? choreId) : 'Deleted chore';
  }

  private format(d: Date): string {
    const mm = String(d.getMonth() + 1).padStart(2, '0');
    const dd = String(d.getDate()).padStart(2, '0');
    return `${d.getFullYear()}-${mm}-${dd}`;
  }
}