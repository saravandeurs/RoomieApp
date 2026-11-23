import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { BehaviorSubject } from 'rxjs';
import { environment } from '../../environments/environment';

// Lecture 10, slides 21 and 34
@Injectable({ providedIn: 'root' })
export class AuthService {
    baseUrl = `${environment.apiUrl}/auth`;
    private TOKEN_KEY = 'jwt_token';
    private loggedIn = new BehaviorSubject<boolean>(this.hasToken());

    constructor(private http: HttpClient) { }
    private hasToken(): boolean {
        return !!localStorage.getItem(this.TOKEN_KEY);
    }

    login(username: string, password: string) {
        return this.http.post<any>(`${this.baseUrl}/login`, { username, password })
            .pipe(
                tap(res => {
                    localStorage.setItem(this.TOKEN_KEY, res.token);
                    this.loggedIn.next(true);
                })
            );
    }

    logout() {
        localStorage.removeItem(this.TOKEN_KEY);
        this.loggedIn.next(false);
    }

    isLoggedIn(): boolean {
        return this.loggedIn.value;
    }
    get isLoggedIn$() {
        return this.loggedIn.asObservable();
    }

    getToken(): string | null {
        return localStorage.getItem(this.TOKEN_KEY);
    }
}
