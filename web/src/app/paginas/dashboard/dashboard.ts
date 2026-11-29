import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { Dashboard as DashboardModel, SincronizacaoLog } from '../../models/sincronizacao';
import { SincronizacaoService } from '../../services/sincronizacao.service';
import { MensagemService } from '../../services/mensagem.service';
import { AuthService } from '../../services/auth.service';

type Acao = 'importar' | 'enviar' | 'completa';

@Component({
  selector: 'app-dashboard',
  imports: [DatePipe, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class Dashboard implements OnInit {
  private readonly sincronizacao = inject(SincronizacaoService);
  private readonly mensagens = inject(MensagemService);
  /** Só quem tem o menu Configurações vê os atalhos para lá. */
  protected readonly podeConfigurar = inject(AuthService).temMenu('configuracoes');

  protected readonly dados = signal<DashboardModel | null>(null);
  protected readonly executando = signal<Acao | null>(null);

  ngOnInit(): void {
    this.carregar();
  }

  protected carregar(): void {
    this.sincronizacao.dashboard().subscribe({
      next: (d) => this.dados.set(d),
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  protected executar(acao: Acao): void {
    const chamadas: Record<Acao, () => Observable<unknown>> = {
      importar: () => this.sincronizacao.importarOlx(),
      enviar: () => this.sincronizacao.enviarCatalogo(),
      completa: () => this.sincronizacao.completa(),
    };

    this.executando.set(acao);
    chamadas[acao]().subscribe({
      next: (resultado) => {
        this.executando.set(null);
        this.avisarResultado(resultado);
        this.carregar();
      },
      error: (m: string) => {
        this.executando.set(null);
        this.mensagens.erro(m);
        this.carregar();
      },
    });
  }

  private avisarResultado(resultado: unknown): void {
    const logs: SincronizacaoLog[] = [];
    const r = resultado as Partial<SincronizacaoLog> & { importacao?: SincronizacaoLog; envio?: SincronizacaoLog };
    if (r.importacao) logs.push(r.importacao);
    if (r.envio) logs.push(r.envio);
    if (r.tipo) logs.push(r as SincronizacaoLog);

    for (const log of logs) {
      if (log.sucesso) this.mensagens.sucesso(log.mensagem ?? 'Concluído.');
      else this.mensagens.aviso(log.mensagem ?? 'Concluído com problemas.');
    }
  }
}
