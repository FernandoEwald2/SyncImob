import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';
import { PagedResponse } from '../models/paged-response';
import {
  Dashboard,
  ImportacaoNavegador,
  PreviaOlx,
  ResultadoSincronizacao,
  SincronizacaoLog,
  StatusLote,
  TipoSincronizacao,
} from '../models/sincronizacao';

@Injectable({ providedIn: 'root' })
export class SincronizacaoService {
  private readonly api = inject(ApiService);

  dashboard(): Observable<Dashboard> {
    return this.api.get<Dashboard>('Sincronizacao/dashboard');
  }

  importarOlx(): Observable<SincronizacaoLog> {
    return this.api.post<SincronizacaoLog>('Sincronizacao/importar-olx');
  }

  importarNavegador(dados: ImportacaoNavegador): Observable<SincronizacaoLog> {
    return this.api.post<SincronizacaoLog>('Sincronizacao/importar-navegador', dados);
  }

  enviarCatalogo(): Observable<SincronizacaoLog> {
    return this.api.post<SincronizacaoLog>('Sincronizacao/enviar-catalogo');
  }

  completa(): Observable<ResultadoSincronizacao> {
    return this.api.post<ResultadoSincronizacao>('Sincronizacao/completa');
  }

  previaOlx(): Observable<PreviaOlx> {
    return this.api.post<PreviaOlx>('Sincronizacao/previa-olx');
  }

  logs(page: number, pageSize: number, tipo?: TipoSincronizacao | ''): Observable<PagedResponse<SincronizacaoLog>> {
    return this.api.get<PagedResponse<SincronizacaoLog>>('Sincronizacao/logs', { page, pageSize, tipo });
  }

  lote(handle: string): Observable<StatusLote> {
    return this.api.get<StatusLote>(`Sincronizacao/lotes/${encodeURIComponent(handle)}`);
  }
}
