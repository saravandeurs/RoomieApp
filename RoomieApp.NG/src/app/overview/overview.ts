import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ChoreAssignment } from '../models/chore-assignment';
import { OverviewService } from '../services/overview';

export interface TenantStats {
  name: string;
  total: number;
  completed: number;
  pending: number;
  overdue: number;
  completionRate: number;
  reliability: number;
  nextChore: ChoreAssignment | null;
  favoriteRoom: string | null;
  isTop: boolean;
  needsAttention: boolean;
  chores: ChoreAssignment[];
}

@Component({
  selector: 'app-overview',
  imports: [DatePipe],
  templateUrl: './overview.html',
  styleUrl: './overview.css'
})
export class Overview implements OnInit {
  constructor(private overviewService: OverviewService, private cdr: ChangeDetectorRef) { }

  stats: TenantStats[] = [];
  loading = true;
  error: string | null = null;

  ngOnInit(): void {
    this.loadStats();
  }

  // Gets ALL chores (one API call) and calculates the statistics per roommate
  loadStats(): void {
    this.overviewService.getAssignments().subscribe({
      next: (all) => {
        this.stats = this.buildStats(all);
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.error = 'Could not load the overview. Is the API running at http://localhost:5100?';
        this.loading = false;
        this.cdr.markForCheck();
        console.error(err);
      }
    });
  }

  private buildStats(all: ChoreAssignment[]): TenantStats[] {
    const byTenant = new Map<string, ChoreAssignment[]>();
    for (const a of all) {
      // Skip tasks whose roommate was deleted: the API returns "(none)" for them (left join)
      if (a.tenantName === '(none)') {
        continue;
      }
      const list = byTenant.get(a.tenantName) ?? [];
      list.push(a);
      byTenant.set(a.tenantName, list);
    }

    const stats: TenantStats[] = [];
    byTenant.forEach((list, name) => {
      const completed = list.filter(a => a.status === 'Completed').length;
      const pending = list.filter(a => a.status === 'Pending').length;
      const overdue = list.filter(a => a.status === 'Overdue').length;
      const total = list.length;
      const due = completed + overdue;

      const nextChore = list
        .filter(a => a.status !== 'Completed')
        .sort((a, b) => a.dueDate.localeCompare(b.dueDate))[0] ?? null;

      const roomCount = new Map<string, number>();
      list.forEach(a => roomCount.set(a.roomName, (roomCount.get(a.roomName) ?? 0) + 1));
      let favoriteRoom: string | null = null;
      let max = 0;
      roomCount.forEach((count, room) => {
        if (count > max) { max = count; favoriteRoom = room; }
      });

      stats.push({
        name,
        total,
        completed,
        pending,
        overdue,
        completionRate: total ? Math.round((completed / total) * 100) : 0,
        reliability: due ? Math.round((completed / due) * 100) : 100,
        nextChore,
        favoriteRoom,
        isTop: false,
        needsAttention: false,
        chores: [...list].sort((a, b) => a.dueDate.localeCompare(b.dueDate))
      });
    });

    if (stats.length) {
      const bestRate = Math.max(...stats.map(s => s.completionRate));
      const mostOverdue = Math.max(...stats.map(s => s.overdue));
      stats.forEach(s => {
        s.isTop = s.completionRate === bestRate && bestRate > 0;
        s.needsAttention = s.overdue === mostOverdue && mostOverdue > 0;
      });
    }

    return stats.sort((a, b) => b.completionRate - a.completionRate);
  }
}