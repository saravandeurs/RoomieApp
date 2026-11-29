import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Household } from '../models/household';

@Injectable({
  providedIn: 'root'
})
export class HouseholdService {
  private baseUrl = 'http://localhost:5100/api/Household';

  constructor(private http: HttpClient) { }

  getHouseholds(): Observable<Household[]> {
    return this.http.get<Household[]>(this.baseUrl);
  }

  getHousehold(id: string): Observable<Household> {
    return this.http.get<Household>(`${this.baseUrl}/${id}`);
  }
}
