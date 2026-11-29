import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ImportacaoNavegador, SincronizacaoLog } from '../../models/sincronizacao';
import { ImportacaoNavegadorService } from '../../services/importacao-navegador.service';
import { MensagemService } from '../../services/mensagem.service';
import { SincronizacaoService } from '../../services/sincronizacao.service';

/**
 * Recebe os anúncios enviados pelo botão "Enviar ao painel" (favorito do navegador),
 * clicado na página da imobiliária na ZAP Imóveis / Viva Real / OLX.
 */
@Component({
  selector: 'app-importar-navegador',
  imports: [RouterLink],
  templateUrl: './importar-navegador.html',
})
export class ImportarNavegador implements OnInit, OnDestroy {
  private readonly importacao = inject(ImportacaoNavegadorService);
  private readonly sincronizacao = inject(SincronizacaoService);
  private readonly mensagens = inject(MensagemService);

  protected readonly progresso = signal<{ paginas: number; anuncios: number } | null>(null);
  protected readonly dados = signal<ImportacaoNavegador | null>(null);
  protected readonly resultado = signal<SincronizacaoLog | null>(null);
  protected readonly importando = signal(false);
  protected readonly semJanela = signal(false);
  /** Passou muito tempo sem receber nada da aba do portal. */
  protected readonly demorou = signal(false);
  private limite?: ReturnType<typeof setTimeout>;

  protected readonly site = computed(() => {
    const origem = this.dados()?.origem;
    return origem ? new URL(origem).hostname.replace(/^www\./, '') : '';
  });

  private avisoPronto?: ReturnType<typeof setInterval>;
  private readonly aoReceber = (e: MessageEvent) => this.receber(e);

  ngOnInit(): void {
    window.addEventListener('message', this.aoReceber);

    const abridor = window.opener as Window | null;
    if (!abridor) {
      this.semJanela.set(true);
      return;
    }
    // Avisa a página da ZAP/OLX que o painel está pronto para receber
    const avisar = () => abridor.postMessage({ tipo: 'wa-pronto' }, '*');
    avisar();
    this.avisoPronto = setInterval(avisar, 1000);
    this.limite = setTimeout(() => this.demorou.set(!this.dados()), 120_000);
  }

  ngOnDestroy(): void {
    window.removeEventListener('message', this.aoReceber);
    clearInterval(this.avisoPronto);
    clearTimeout(this.limite);
  }

  private receber(e: MessageEvent): void {
    // Só aceita mensagens vindas dos portais
    if (!this.importacao.origemPermitida(e.origin) || !e.data || typeof e.data !== 'object') return;

    if (e.data.tipo === 'wa-progresso') {
      this.progresso.set({ paginas: Number(e.data.paginas) || 0, anuncios: Number(e.data.anuncios) || 0 });
    } else if (e.data.tipo === 'wa-dados' && Array.isArray(e.data.paginas)) {
      clearInterval(this.avisoPronto);
      this.dados.set({
        origem: String(e.data.origem ?? ''),
        completa: e.data.completa === true,
        paginas: e.data.paginas
          .filter((p: unknown) => p && typeof p === 'object')
          .map((p: { transacao?: unknown; jsons?: unknown }) => ({
            transacao: typeof p.transacao === 'string' ? p.transacao : null,
            jsons: Array.isArray(p.jsons) ? p.jsons.filter((j): j is string => typeof j === 'string') : [],
          })),
      });
    }
  }

  protected importar(): void {
    const dados = this.dados();
    if (!dados) return;
    this.importando.set(true);
    this.sincronizacao.importarNavegador(dados).subscribe({
      next: (r) => {
        this.resultado.set(r);
        this.importando.set(false);
        if (r.sucesso) this.mensagens.sucesso(r.mensagem ?? 'Anúncios importados.');
        else this.mensagens.erro(r.mensagem ?? 'Não foi possível importar.');
      },
      error: (m: string) => {
        this.importando.set(false);
        this.mensagens.erro(m);
      },
    });
  }
}
