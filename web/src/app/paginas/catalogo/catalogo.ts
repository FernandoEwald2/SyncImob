import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ConferenciaCatalogoComponent } from '../../componentes/conferencia-catalogo/conferencia-catalogo';
import { CatalogoInfo, ProdutoCatalogo } from '../../models/catalogo';
import { Imovel } from '../../models/imovel';
import { CatalogoService } from '../../services/catalogo.service';
import { ImovelService } from '../../services/imovel.service';
import { MensagemService } from '../../services/mensagem.service';

@Component({
  selector: 'app-catalogo',
  imports: [FormsModule, RouterLink, ConferenciaCatalogoComponent],
  templateUrl: './catalogo.html',
})
export class Catalogo implements OnInit {
  private readonly catalogoService = inject(CatalogoService);
  private readonly imovelService = inject(ImovelService);
  private readonly mensagens = inject(MensagemService);

  protected readonly info = signal<CatalogoInfo | null>(null);
  protected readonly produtos = signal<ProdutoCatalogo[]>([]);
  protected readonly carregado = signal(false);
  protected readonly erro = signal('');
  protected readonly filtro = signal<'todos' | 'vinculados' | 'naoVinculados'>('todos');

  /** Imóveis sem vínculo, para o seletor "vincular". */
  protected readonly imoveisDisponiveis = signal<Imovel[]>([]);
  protected readonly vinculando = signal<string | null>(null);
  protected imovelEscolhido = '';

  protected readonly produtosFiltrados = computed(() => {
    const f = this.filtro();
    return this.produtos().filter((p) => (f === 'todos' ? true : f === 'vinculados' ? p.vinculadoOlx : !p.vinculadoOlx));
  });

  protected readonly totalVinculados = computed(() => this.produtos().filter((p) => p.vinculadoOlx).length);

  ngOnInit(): void {
    this.carregar();
  }

  protected carregar(): void {
    this.erro.set('');
    this.catalogoService.info().subscribe({
      next: (i) => this.info.set(i),
      error: (m: string) => this.erro.set(m),
    });
    this.catalogoService.produtos().subscribe({
      next: (p) => {
        this.produtos.set(p);
        this.carregado.set(true);
      },
      error: (m: string) => {
        this.erro.set(m);
        this.carregado.set(true);
      },
    });
  }

  protected abrirVinculo(produto: ProdutoCatalogo): void {
    this.vinculando.set(produto.retailerId);
    this.imovelEscolhido = '';
    this.imovelService.listar({ page: 1, pageSize: 100 }).subscribe({
      next: (r) => this.imoveisDisponiveis.set(r.items.filter((i) => !i.retailerIdVinculado)),
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  protected confirmarVinculo(produto: ProdutoCatalogo): void {
    if (!this.imovelEscolhido || !produto.retailerId) return;
    this.imovelService.vincular(this.imovelEscolhido, produto.retailerId).subscribe({
      next: () => {
        this.vinculando.set(null);
        this.mensagens.sucesso('Vinculado. O produto será atualizado com os dados do anúncio no próximo envio.');
        this.carregar();
      },
      error: (m: string) => this.mensagens.erro(m),
    });
  }
}
