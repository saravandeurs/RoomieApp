import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ChoreAssignment } from '../models/chore-assignment';
import { TenantSummary } from '../models/tenant-summary';
import { OverviewService } from '../services/overview';

@Component({
  selector: 'app-overview',
  imports: [FormsModule],
  templateUrl: './overview.html',
  styleUrl: './overview.css'
})
export class Overview implements OnInit {
  private overviewService = inject(OverviewService);

  assignments: ChoreAssignment[] = [];
  summary: TenantSummary[] = [];
  statusFilter = '';
  loading = true;
  error: string | null = null;

  ngOnInit(): void {
    this.loadAssignments();
    this.overviewService.getSummary().subscribe({
      next: (summary) => (this.summary = summary),
      error: (err) => console.error(err)
    });
  }

  loadAssignments(): void {
    this.loading = true;
    this.overviewService.getAssignments(this.statusFilter || undefined).subscribe({
      next: (assignments) => {
        this.assignments = assignments;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Could not load the overview. Is the API running at http://localhost:5100?';
        this.loading = false;
        console.error(err);
      }
    });
  }
}
