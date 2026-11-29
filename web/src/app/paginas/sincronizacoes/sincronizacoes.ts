import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PagedResponse } from '../../models/paged-response';
import { SincronizacaoLog, StatusLote, TipoSincronizacao } from '../../models/sincronizacao';
import { SincronizacaoService } from '../../services/sincronizacao.service';
import { MensagemService } from '../../services/mensagem.service';
import { Paginacao } from '../../componentes/paginacao/paginacao';

@Component({
  selector: 'app-sincronizacoes',
  imports: [DatePipe, FormsModule, Paginacao],
  templateUrl: './sincronizacoes.html',
})
export class Sincronizacoes implements OnInit {
  private readonly sincronizacao = inject(SincronizacaoService);
  private readonly mensagens = inject(MensagemService);

  protected readonly resultado = signal<PagedResponse<SincronizacaoLog> | null>(null);
  protected readonly lote = signal<StatusLote | null>(null);
  protected tipo: TipoSincronizacao | '' = '';
  private pagina = 1;

  ngOnInit(): void {
    this.carregar();
  }

  protected carregar(pagina = this.pagina): void {
    this.pagina = pagina;
    this.sincronizacao.logs(pagina, 20, this.tipo).subscribe({
      next: (r) => this.resultado.set(r),
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  protected verLote(handle: string): void {
    this.sincronizacao.lote(handle).subscribe({
      next: (l) => this.lote.set(l),
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  protected rotuloTipo(tipo: TipoSincronizacao): string {
    return tipo === 'ImportacaoOlx' ? 'Leitura dos anúncios' : 'Envio ao catálogo';
  }
}
