import { Component, OnInit, inject, input, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Imovel } from '../../models/imovel';
import { ImovelService } from '../../services/imovel.service';
import { MensagemService } from '../../services/mensagem.service';
import { StatusBadge } from '../../componentes/status-badge/status-badge';

@Component({
  selector: 'app-imovel-detalhe',
  imports: [ReactiveFormsModule, RouterLink, CurrencyPipe, DatePipe, StatusBadge],
  templateUrl: './imovel-detalhe.html',
  styleUrl: './imovel-detalhe.scss',
})
export class ImovelDetalhe implements OnInit {
  /** Vem da rota (:id) graças ao withComponentInputBinding. */
  readonly id = input.required<string>();

  private readonly imovelService = inject(ImovelService);
  private readonly mensagens = inject(MensagemService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  protected readonly imovel = signal<Imovel | null>(null);
  protected readonly fotoAtual = signal(0);
  protected readonly salvando = signal(false);

  protected readonly form = this.fb.group({
    sincronizarNoCatalogo: [true],
    tituloPersonalizado: ['', [Validators.maxLength(200)]],
    descricaoPersonalizada: ['', [Validators.maxLength(9000)]],
    precoPersonalizado: [null as number | null, [Validators.min(0)]],
  });

  protected readonly formVinculo = this.fb.group({
    retailerId: ['', [Validators.maxLength(100)]],
  });

  ngOnInit(): void {
    this.imovelService.obter(this.id()).subscribe({
      next: (i) => this.preencher(i),
      error: (m: string) => {
        this.mensagens.erro(m);
        void this.router.navigate(['/painel/imoveis']);
      },
    });
  }

  protected salvar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    this.salvando.set(true);
    this.imovelService
      .atualizar(this.id(), {
        sincronizarNoCatalogo: !!v.sincronizarNoCatalogo,
        tituloPersonalizado: v.tituloPersonalizado || null,
        descricaoPersonalizada: v.descricaoPersonalizada || null,
        precoPersonalizado: v.precoPersonalizado ?? null,
      })
      .subscribe({
        next: (i) => {
          this.salvando.set(false);
          this.preencher(i);
          this.mensagens.sucesso('Salvo. As mudanças vão para o catálogo no próximo envio.');
        },
        error: (m: string) => {
          this.salvando.set(false);
          this.mensagens.erro(m);
        },
      });
  }

  protected vincular(): void {
    const retailerId = this.formVinculo.getRawValue().retailerId?.trim() || null;
    this.imovelService.vincular(this.id(), retailerId).subscribe({
      next: (i) => {
        this.preencher(i);
        this.mensagens.sucesso(retailerId ? 'Vinculado ao produto existente do catálogo.' : 'Vínculo removido.');
      },
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  protected inativar(): void {
    if (!confirm('Inativar este imóvel? Ele será removido do catálogo do WhatsApp no próximo envio.')) return;
    this.imovelService.inativar(this.id()).subscribe({
      next: () => {
        this.mensagens.sucesso('Imóvel inativado.');
        void this.router.navigate(['/painel/imoveis']);
      },
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  private preencher(i: Imovel): void {
    this.imovel.set(i);
    this.fotoAtual.set(0);
    this.form.reset({
      sincronizarNoCatalogo: i.sincronizarNoCatalogo,
      tituloPersonalizado: i.tituloPersonalizado ?? '',
      descricaoPersonalizada: i.descricaoPersonalizada ?? '',
      precoPersonalizado: i.precoPersonalizado,
    });
    this.formVinculo.reset({ retailerId: i.retailerIdVinculado ?? '' });
  }
}
