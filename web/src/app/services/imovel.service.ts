import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';
import { Imovel, ImovelFiltro, ImovelUpdate } from '../models/imovel';
import { PagedResponse } from '../models/paged-response';

@Injectable({ providedIn: 'root' })
export class ImovelService {
  private readonly api = inject(ApiService);

  listar(filtro: ImovelFiltro): Observable<PagedResponse<Imovel>> {
    return this.api.get<PagedResponse<Imovel>>('Imovel', { ...filtro });
  }

  obter(id: string): Observable<Imovel> {
    return this.api.get<Imovel>(`Imovel/${id}`);
  }

  atualizar(id: string, dados: ImovelUpdate): Observable<Imovel> {
    return this.api.put<Imovel>(`Imovel/${id}`, dados);
  }

  vincular(id: string, retailerId: string | null): Observable<Imovel> {
    return this.api.put<Imovel>(`Imovel/${id}/vincular`, { retailerId });
  }

  confirmarNovo(id: string, confirmado = true): Observable<Imovel> {
    return this.api.put<Imovel>(`Imovel/${id}/confirmar-novo?confirmado=${confirmado}`, {});
  }

  importarUrl(url: string): Observable<Imovel> {
    return this.api.post<Imovel>('Imovel/importar-url', { url });
  }

  inativar(id: string): Observable<void> {
    return this.api.delete<void>(`Imovel/${id}`);
  }
}
