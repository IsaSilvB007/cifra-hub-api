import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../services/auth.service';
import { ToastService } from '../services/toast.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const toastService = inject(ToastService);

  const isApiRequest = req.url.startsWith(environment.apiUrl);
  const isPublicAuthRoute =
    req.url.includes('/api/auth/login') || req.url.includes('/api/auth/registrar');

  const token = isApiRequest && !isPublicAuthRoute ? authService.getToken() : null;

  const request = token
    ? req.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`,
        },
      })
    : req;

  return next(request).pipe(
    catchError((error: unknown) => {
      if (
        error instanceof HttpErrorResponse &&
        error.status === 401 &&
        isApiRequest &&
        !isPublicAuthRoute
      ) {
        authService.logout(true);
        toastService.info('Sua sessão expirou. Faça login novamente.');
      }

      return throwError(() => error);
    }),
  );
};
