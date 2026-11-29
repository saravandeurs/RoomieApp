import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ChoreAssignment } from '../models/chore-assignment';

@Injectable({
  providedIn: 'root'
})
export class OverviewService {
  private baseUrl = 'http://localhost:5100/api/Overview';

  constructor(private http: HttpClient) { }

  // GET /api/Overview: every task with names instead of ids
  getAssignments(): Observable<ChoreAssignment[]> {
    return this.http.get<ChoreAssignment[]>(this.baseUrl);
  }
}
