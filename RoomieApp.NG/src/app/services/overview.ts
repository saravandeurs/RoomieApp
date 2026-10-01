import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ChoreAssignment } from '../models/chore-assignment';
import { TenantSummary } from '../models/tenant-summary';

@Injectable({
  providedIn: 'root'
})
export class OverviewService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}/Overview`;

  // status is optional, e.g. "Pending" — matches GET /api/Overview?status=Pending
  getAssignments(status?: string): Observable<ChoreAssignment[]> {
    const url = status ? `${this.baseUrl}?status=${encodeURIComponent(status)}` : this.baseUrl;
    return this.http.get<ChoreAssignment[]>(url);
  }

  getSummary(): Observable<TenantSummary[]> {
    return this.http.get<TenantSummary[]>(`${this.baseUrl}/summary`);
  }
}
