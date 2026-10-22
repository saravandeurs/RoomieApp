import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ChoreAssignment } from '../models/chore-assignment';
import { TenantSummary } from '../models/tenant-summary';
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
  imports: [FormsModule],
  templateUrl: './overview.html',
  styleUrl: './overview.css'
})
export class Overview implements OnInit {
  private overviewService = inject(OverviewService);
  private cdr = inject(ChangeDetectorRef);

  assignments: ChoreAssignment[] = [];
  summary: TenantSummary[] = [];
  stats: TenantStats[] = [];
  statusFilter = '';
  loading = true;
  error: string | null = null;

  ngOnInit(): void {
    this.loadAssignments();
    this.loadStats();
    this.overviewService.getSummary().subscribe({
      next: (summary) => {
        this.summary = summary;
        this.cdr.detectChanges();
      },
      error: (err) => console.error(err)
    });
  }

  loadAssignments(): void {
    this.loading = true;
    this.overviewService.getAssignments(this.statusFilter || undefined).subscribe({
      next: (assignments) => {
        this.assignments = assignments;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Could not load the overview. Is the API running at http://localhost:5100?';
        this.loading = false;
        this.cdr.detectChanges();
        console.error(err);
      }
    });
  }

  // Henter ALLE opgaver (uden filter), så statistikken altid er komplet
  loadStats(): void {
    this.overviewService.getAssignments(undefined).subscribe({
      next: (all) => {
        this.stats = this.buildStats(all);
        this.cdr.detectChanges();
      },
      error: (err) => console.error(err)
    });
  }

  private buildStats(all: ChoreAssignment[]): TenantStats[] {
    const byTenant = new Map<string, ChoreAssignment[]>();
    for (const a of all) {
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