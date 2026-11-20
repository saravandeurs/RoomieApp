import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ChoreAssignment } from '../models/chore-assignment';

@Injectable({
  providedIn: 'root'
})
export class OverviewService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}/Overview`;

  // GET /api/Overview: every task with names instead of ids
  getAssignments(): Observable<ChoreAssignment[]> {
    return this.http.get<ChoreAssignment[]>(this.baseUrl);
  }
}
