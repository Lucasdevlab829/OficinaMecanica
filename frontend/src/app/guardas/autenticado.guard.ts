import { inject } from '@angular/core';
import { CanActivateChildFn, Router } from '@angular/router';
import { AuthService } from '../servicos/auth.service';

export const autenticadoGuard: CanActivateChildFn = () =>
  inject(AuthService).logado() || inject(Router).createUrlTree(['/login']);
