import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Imovel, ImovelFiltro } from '../../models/imovel';
import { PagedResponse } from '../../models/paged-response';
import { ImovelService } from '../../services/imovel.service';
import { MensagemService } from '../../services/mensagem.service';
import { Paginacao } from '../../componentes/paginacao/paginacao';
import { StatusBadge } from '../../componentes/status-badge/status-badge';

@Component({
  selector: 'app-imoveis',
  imports: [FormsModule, RouterLink, CurrencyPipe, Paginacao, StatusBadge],
  templateUrl: './imoveis.html',
})
export class Imoveis implements OnInit {
  private readonly imovelService = inject(ImovelService);
  private readonly mensagens = inject(MensagemService);

  protected readonly resultado = signal<PagedResponse<Imovel> | null>(null);
  protected filtro: ImovelFiltro = { page: 1, pageSize: 20, busca: '', status: '', sincronizarNoCatalogo: '', incluirRemovidos: false };
  protected urlImportacao = '';
  protected readonly importando = signal(false);

  ngOnInit(): void {
    this.carregar();
  }

  protected carregar(): void {
    this.imovelService.listar(this.filtro).subscribe({
      next: (r) => this.resultado.set(r),
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  protected buscar(): void {
    this.filtro.page = 1;
    this.carregar();
  }

  protected mudarPagina(pagina: number): void {
    this.filtro.page = pagina;
    this.carregar();
  }

  protected alternarCatalogo(imovel: Imovel): void {
    this.imovelService
      .atualizar(imovel.id, {
        sincronizarNoCatalogo: !imovel.sincronizarNoCatalogo,
        tituloPersonalizado: imovel.tituloPersonalizado,
        descricaoPersonalizada: imovel.descricaoPersonalizada,
        precoPersonalizado: imovel.precoPersonalizado,
      })
      .subscribe({
        next: () => {
          this.mensagens.sucesso('Alterado. Será aplicado no próximo envio ao catálogo.');
          this.carregar();
        },
        error: (m: string) => this.mensagens.erro(m),
      });
  }

  protected importarUrl(): void {
    if (!this.urlImportacao.trim()) return;
    this.importando.set(true);
    this.imovelService.importarUrl(this.urlImportacao.trim()).subscribe({
      next: (i) => {
        this.importando.set(false);
        this.urlImportacao = '';
        this.mensagens.sucesso(`Importado: ${i.titulo}`);
        this.carregar();
      },
      error: (m: string) => {
        this.importando.set(false);
        this.mensagens.erro(m);
      },
    });
  }
}
