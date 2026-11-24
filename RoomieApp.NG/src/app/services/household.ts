import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Household } from '../models/household';

@Injectable({
  providedIn: 'root'
})
export class HouseholdService {
  private baseUrl = `${environment.apiUrl}/Household`;

  constructor(private http: HttpClient) { }

  getHouseholds(): Observable<Household[]> {
    return this.http.get<Household[]>(this.baseUrl);
  }

  getHousehold(id: string): Observable<Household> {
    return this.http.get<Household>(`${this.baseUrl}/${id}`);
  }
}
