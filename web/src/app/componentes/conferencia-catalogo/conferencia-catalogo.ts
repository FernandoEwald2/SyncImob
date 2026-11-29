import { Component, computed, inject, output, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ConferenciaCatalogo, SugestaoVinculo } from '../../models/catalogo';
import { CatalogoService } from '../../services/catalogo.service';
import { ImovelService } from '../../services/imovel.service';
import { MensagemService } from '../../services/mensagem.service';

/**
 * Confere quais imóveis lidos dos portais já estão no catálogo do WhatsApp
 * (produtos cadastrados à mão) e permite vinculá-los, para não criar duplicados.
 */
@Component({
  selector: 'app-conferencia-catalogo',
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './conferencia-catalogo.html',
  styleUrl: './conferencia-catalogo.scss',
})
export class ConferenciaCatalogoComponent {
  private readonly catalogoService = inject(CatalogoService);
  private readonly imovelService = inject(ImovelService);
  private readonly mensagens = inject(MensagemService);

  /** Avisa a página quando algo foi vinculado (para recarregar a lista de produtos). */
  readonly alterado = output<void>();

  protected readonly resultado = signal<ConferenciaCatalogo | null>(null);
  protected readonly conferindo = signal(false);
  protected readonly erro = signal('');
  protected readonly selecionados = signal<Set<string>>(new Set());

  protected readonly totalSelecionados = computed(() => this.selecionados().size);

  protected conferir(): void {
    this.conferindo.set(true);
    this.erro.set('');
    this.catalogoService.conferencia().subscribe({
      next: (r) => {
        this.resultado.set(r);
        // Já deixa marcados os pares mais prováveis
        this.selecionados.set(new Set(r.sugestoes.filter((s) => s.pontuacao >= 80).map((s) => s.imovelId)));
        this.conferindo.set(false);
      },
      error: (m: string) => {
        this.erro.set(m);
        this.conferindo.set(false);
      },
    });
  }

  protected alternar(s: SugestaoVinculo): void {
    const novo = new Set(this.selecionados());
    if (novo.has(s.imovelId)) novo.delete(s.imovelId);
    else novo.add(s.imovelId);
    this.selecionados.set(novo);
  }

  protected vincularSelecionados(): void {
    const itens = (this.resultado()?.sugestoes ?? [])
      .filter((s) => this.selecionados().has(s.imovelId) && s.produtoRetailerId)
      .map((s) => ({ imovelId: s.imovelId, retailerId: s.produtoRetailerId! }));
    if (itens.length === 0) return;

    this.catalogoService.vincularLote(itens).subscribe({
      next: (r) => {
        this.mensagens.sucesso(`${r.vinculados} imóvel(is) vinculado(s). No próximo envio esses produtos são atualizados, sem duplicar.`);
        this.alterado.emit();
        this.conferir();
      },
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  /** O usuário garante que não é o mesmo imóvel: ele poderá ser criado como produto novo. */
  protected ehOutroImovel(s: SugestaoVinculo): void {
    this.imovelService.confirmarNovo(s.imovelId).subscribe({
      next: () => {
        this.mensagens.sucesso('Ok, esse imóvel será criado como produto novo no próximo envio.');
        this.conferir();
      },
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  protected classePontuacao(p: number): string {
    return p >= 80 ? 'text-bg-success' : p >= 65 ? 'text-bg-warning' : 'text-bg-secondary';
  }
}
