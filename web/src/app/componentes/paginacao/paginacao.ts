import { Component, computed, input, output } from '@angular/core';

@Component({
  selector: 'app-paginacao',
  templateUrl: './paginacao.html',
})
export class Paginacao {
  readonly pagina = input.required<number>();
  readonly totalPaginas = input.required<number>();
  readonly totalItens = input<number>(0);
  readonly mudarPagina = output<number>();

  /** Mostra no máximo 5 números ao redor da página atual. */
  protected readonly paginas = computed(() => {
    const total = this.totalPaginas();
    const atual = this.pagina();
    const inicio = Math.max(1, Math.min(atual - 2, total - 4));
    const fim = Math.min(total, inicio + 4);
    return Array.from({ length: fim - inicio + 1 }, (_, i) => inicio + i);
  });

  protected ir(p: number): void {
    if (p >= 1 && p <= this.totalPaginas() && p !== this.pagina()) this.mudarPagina.emit(p);
  }
}
