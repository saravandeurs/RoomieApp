import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ChoreAssignment } from '../models/chore-assignment';

@Injectable({
  providedIn: 'root'
})
export class OverviewService {
  private baseUrl = `${environment.apiUrl}/Overview`;

  constructor(private http: HttpClient) { }

  // GET /api/Overview: every task with names instead of ids
  getAssignments(): Observable<ChoreAssignment[]> {
    return this.http.get<ChoreAssignment[]>(this.baseUrl);
  }
}
