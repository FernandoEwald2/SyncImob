import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = (_route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) {
    return true;
  }

  authService.logout();
  // Volta para a mesma tela depois do login (ex.: importação vinda do navegador)
  return router.createUrlTree(['/login'], { queryParams: { voltarPara: state.url } });
};
