import { Component, inject, NgZone, OnInit } from '@angular/core';
import { Schedule } from '../models/schedule';
import { ScheduleService } from '../services/schedule';

@Component({
  selector: 'app-schedule-list',
  imports: [],
  templateUrl: './schedule-list.html',
  styleUrl: './schedule-list.css'
})
export class ScheduleList implements OnInit {
  private scheduleService = inject(ScheduleService);
  private ngZone = inject(NgZone);

  schedules: Schedule[] = [];
  loading = true;
  error: string | null = null;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.scheduleService.getSchedules().subscribe({
      next: (schedules) => {
        this.ngZone.run(() => {
          this.schedules = schedules;
          this.loading = false;
        });
      },
      error: (err) => {
        this.ngZone.run(() => {
          this.error = 'Could not load the schedule. Is the API running at http://localhost:5100?';
          this.loading = false;
        });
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
