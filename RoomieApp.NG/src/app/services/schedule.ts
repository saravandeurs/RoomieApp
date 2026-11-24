import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Schedule } from '../models/schedule';

@Injectable({
  providedIn: 'root'
})
export class ScheduleService {
  private baseUrl = `${environment.apiUrl}/Schedule`;

  constructor(private http: HttpClient) { }

  getSchedules(): Observable<Schedule[]> {
    return this.http.get<Schedule[]>(this.baseUrl);
  }

  getSchedulesForTenant(tenantId: string): Observable<Schedule[]> {
    return this.http.get<Schedule[]>(`${this.baseUrl}/tenant/${tenantId}`);
  }

  getSchedule(id: string): Observable<Schedule> {
    return this.http.get<Schedule>(`${this.baseUrl}/${id}`);
  }

  createSchedule(schedule: Schedule): Observable<void> {
    return this.http.post<void>(this.baseUrl, schedule);
  }

  updateSchedule(schedule: Schedule): Observable<void> {
    return this.http.put<void>(this.baseUrl, schedule);
  }

  markAsCompleted(id: string): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/complete`, {});
  }

  deleteSchedule(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
