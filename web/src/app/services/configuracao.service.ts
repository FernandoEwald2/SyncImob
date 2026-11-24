import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';
import { Configuracao, ConfiguracaoUpdate } from '../models/configuracao';

@Injectable({ providedIn: 'root' })
export class ConfiguracaoService {
  private readonly api = inject(ApiService);

  obter(): Observable<Configuracao> {
    return this.api.get<Configuracao>('Configuracao');
  }

  salvar(dados: ConfiguracaoUpdate): Observable<Configuracao> {
    return this.api.put<Configuracao>('Configuracao', dados);
  }
}
