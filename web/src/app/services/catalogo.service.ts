import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';
import { CatalogoInfo, ProdutoCatalogo } from '../models/catalogo';

@Injectable({ providedIn: 'root' })
export class CatalogoService {
  private readonly api = inject(ApiService);

  info(): Observable<CatalogoInfo> {
    return this.api.get<CatalogoInfo>('Catalogo/info');
  }

  produtos(): Observable<ProdutoCatalogo[]> {
    return this.api.get<ProdutoCatalogo[]>('Catalogo/produtos');
  }
}
