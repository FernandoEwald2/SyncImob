import { HttpContextToken, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { LoadingService } from './loading.service';

/** Marca uma requisição de fundo (ex.: renovar a sessão) para não mostrar o "carregando". */
export const SEM_CARREGANDO = new HttpContextToken<boolean>(() => false);

export const loadingInterceptor: HttpInterceptorFn = (req, next) => {
  if (req.context.get(SEM_CARREGANDO)) return next(req);
  return inject(LoadingService).trackObservable(next(req));
};
