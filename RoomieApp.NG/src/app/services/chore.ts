import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Chore } from '../models/chore';

@Injectable({
  providedIn: 'root'
})
export class ChoreService {
  private baseUrl = `${environment.apiUrl}/Chore`;

  constructor(private http: HttpClient) { }

  getChores(): Observable<Chore[]> {
    return this.http.get<Chore[]>(this.baseUrl);
  }

  getChore(id: string): Observable<Chore> {
    return this.http.get<Chore>(`${this.baseUrl}/${id}`);
  }

  createChore(chore: Chore): Observable<void> {
    return this.http.post<void>(this.baseUrl, chore);
  }

  updateChore(chore: Chore): Observable<void> {
    return this.http.put<void>(this.baseUrl, chore);
  }

  deleteChore(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
