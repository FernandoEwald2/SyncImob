import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Configuracao, ConfiguracaoUpdate, TipoFonteOlx } from '../../models/configuracao';
import { PreviaOlx } from '../../models/sincronizacao';
import { CatalogoInfo } from '../../models/catalogo';
import { ConfiguracaoService } from '../../services/configuracao.service';
import { SincronizacaoService } from '../../services/sincronizacao.service';
import { CatalogoService } from '../../services/catalogo.service';
import { AuthService } from '../../services/auth.service';
import { MensagemService } from '../../services/mensagem.service';
import { ImportacaoNavegadorService } from '../../services/importacao-navegador.service';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';

@Component({
  selector: 'app-configuracoes',
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './configuracoes.html',
})
export class Configuracoes implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly configuracaoService = inject(ConfiguracaoService);
  private readonly sincronizacaoService = inject(SincronizacaoService);
  private readonly catalogoService = inject(CatalogoService);
  private readonly authService = inject(AuthService);
  private readonly mensagens = inject(MensagemService);
  private readonly sanitizer = inject(DomSanitizer);

  /** Favorito "Enviar ao painel". O código é gerado por nós (não vem de fora), por isso pode ser marcado como seguro. */
  protected readonly bookmarklet: SafeUrl = this.sanitizer.bypassSecurityTrustUrl(inject(ImportacaoNavegadorService).bookmarklet());

  protected readonly atual = signal<Configuracao | null>(null);
  protected readonly previa = signal<PreviaOlx | null>(null);
  protected readonly catalogo = signal<CatalogoInfo | null>(null);
  protected readonly testando = signal<'olx' | 'meta' | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    metaCatalogoId: [''],
    metaAccessToken: [''],
    metaApiVersao: ['v23.0', [Validators.required, Validators.pattern(/^v\d+\.\d+$/)]],
    marca: ['Imóveis', [Validators.required, Validators.maxLength(100)]],
    tipoFonte: ['PaginaOlx' as TipoFonteOlx],
    olxUrl: [''],
    feedXmlUrl: [''],
    maxPaginas: [10, [Validators.min(1), Validators.max(50)]],
    buscarDetalhes: [true],
    sincronizacaoAutomatica: [false],
    intervaloMinutos: [60, [Validators.min(15), Validators.max(1440)]],
  });

  protected readonly formSenha = this.fb.nonNullable.group({
    senhaAtual: ['', Validators.required],
    novaSenha: ['', [Validators.required, Validators.minLength(6)]],
  });

  ngOnInit(): void {
    this.configuracaoService.obter().subscribe({
      next: (c) => this.preencher(c),
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  /** Salva e devolve true se deu certo (usado também antes dos testes). */
  protected salvar(depois?: () => void): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.mensagens.aviso('Confira os campos destacados.');
      return;
    }
    const v = this.form.getRawValue();
    const dados: ConfiguracaoUpdate = {
      ...v,
      metaCatalogoId: v.metaCatalogoId || null,
      metaAccessToken: v.metaAccessToken || null,
      olxUrl: v.olxUrl || null,
      feedXmlUrl: v.feedXmlUrl || null,
    };
    this.configuracaoService.salvar(dados).subscribe({
      next: (c) => {
        this.preencher(c);
        if (depois) depois();
        else this.mensagens.sucesso('Configurações salvas.');
      },
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  protected testarOlx(): void {
    this.salvar(() => {
      this.testando.set('olx');
      this.previa.set(null);
      this.sincronizacaoService.previaOlx().subscribe({
        next: (p) => {
          this.testando.set(null);
          this.previa.set(p);
        },
        error: (m: string) => {
          this.testando.set(null);
          this.mensagens.erro(m);
        },
      });
    });
  }

  protected testarMeta(): void {
    this.salvar(() => {
      this.testando.set('meta');
      this.catalogo.set(null);
      this.catalogoService.info().subscribe({
        next: (c) => {
          this.testando.set(null);
          this.catalogo.set(c);
        },
        error: (m: string) => {
          this.testando.set(null);
          this.mensagens.erro(m);
        },
      });
    });
  }

  protected alterarSenha(): void {
    if (this.formSenha.invalid) {
      this.formSenha.markAllAsTouched();
      return;
    }
    const { senhaAtual, novaSenha } = this.formSenha.getRawValue();
    this.authService.alterarSenha(senhaAtual, novaSenha).subscribe({
      next: () => {
        this.formSenha.reset();
        this.mensagens.sucesso('Senha alterada.');
      },
      error: (m: string) => this.mensagens.erro(m),
    });
  }

  private preencher(c: Configuracao): void {
    this.atual.set(c);
    this.form.reset({
      metaCatalogoId: c.metaCatalogoId ?? '',
      metaAccessToken: '',
      metaApiVersao: c.metaApiVersao,
      marca: c.marca,
      tipoFonte: c.tipoFonte,
      olxUrl: c.olxUrl ?? '',
      feedXmlUrl: c.feedXmlUrl ?? '',
      maxPaginas: c.maxPaginas,
      buscarDetalhes: c.buscarDetalhes,
      sincronizacaoAutomatica: c.sincronizacaoAutomatica,
      intervaloMinutos: c.intervaloMinutos,
    });
  }
}
