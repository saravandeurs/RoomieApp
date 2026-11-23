import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

// Lecture 10, slide 22: adds the JWT token to every request to the API
export const jwtInterceptor: HttpInterceptorFn = (req, next) =>
{
    const auth = inject(AuthService);
    const token = auth.getToken();

    if (token)
    {
        req = req.clone({
        setHeaders: { Authorization: `Bearer ${token}` }
        });
    }

    return next(req);
};
