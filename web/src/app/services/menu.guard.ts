import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';
import { ChaveMenu } from '../models/usuario';

/**
 * Só abre a tela se o perfil tiver um dos menus. Sem acesso, leva para a tela inicial do usuário.
 * (A API confere o mesmo menu em cada chamada; isto só evita abrir uma tela que daria "acesso negado".)
 */
export const menuGuard = (...menus: ChaveMenu[]): CanActivateFn => () => {
  const auth = inject(AuthService);
  return auth.temMenu(...menus) ? true : inject(Router).parseUrl(auth.rotaInicial());
};

/** /painel sem tela: vai para o primeiro menu liberado. */
export const telaInicialGuard: CanActivateFn = () => inject(Router).parseUrl(inject(AuthService).rotaInicial());
