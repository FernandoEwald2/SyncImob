import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { SessaoInativaService } from '../../services/sessao-inativa.service';
import { ChaveMenu } from '../../models/usuario';

type MenuItem = { chave: ChaveMenu; label: string; rota: string; icone: string };

@Component({
  selector: 'app-painel',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './painel.html',
  styleUrl: './painel.scss',
})
export class Painel implements OnInit, OnDestroy {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly sessao = inject(SessaoInativaService);

  /** Contagem regressiva do aviso de sessão prestes a expirar (null = sem aviso). */
  protected readonly segundosParaSair = this.sessao.segundosRestantes;

  protected readonly recolhido = signal(false);
  protected readonly nomeUsuario = this.authService.nomeUsuario;
  protected readonly perfil = this.authService.perfil;

  private readonly todosMenus: MenuItem[] = [
    { chave: 'dashboard', label: 'Dashboard', rota: 'dashboard', icone: 'M3 13h8V3H3v10Zm0 8h8v-6H3v6Zm10 0h8V11h-8v10Zm0-18v6h8V3h-8Z' },
    { chave: 'imoveis', label: 'Imóveis', rota: 'imoveis', icone: 'M10 20v-6h4v6h5v-8h3L12 3 2 12h3v8h5Z' },
    {
      chave: 'catalogo', label: 'Catálogo WhatsApp',
      rota: 'catalogo',
      icone: 'M18 6h-2c0-2.21-1.79-4-4-4S8 3.79 8 6H6c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h12c1.1 0 2-.9 2-2V8c0-1.1-.9-2-2-2Zm-6-2c1.1 0 2 .9 2 2h-4c0-1.1.9-2 2-2Zm6 16H6V8h2v2h2V8h4v2h2V8h2v12Z',
    },
    {
      chave: 'sincronizacoes', label: 'Sincronizações',
      rota: 'sincronizacoes',
      icone: 'M12 4V1L8 5l4 4V6c3.31 0 6 2.69 6 6 0 1.01-.25 1.97-.7 2.8l1.46 1.46A7.93 7.93 0 0 0 20 12c0-4.42-3.58-8-8-8Zm0 14c-3.31 0-6-2.69-6-6 0-1.01.25-1.97.7-2.8L5.24 7.74A7.93 7.93 0 0 0 4 12c0 4.42 3.58 8 8 8v3l4-4-4-4v3Z',
    },
    {
      chave: 'configuracoes', label: 'Configurações',
      rota: 'configuracoes',
      icone: 'm19.14 12.94.04-.94-.04-.94 2.03-1.58a.5.5 0 0 0 .12-.64l-1.92-3.32a.5.5 0 0 0-.6-.22l-2.39.96a7.03 7.03 0 0 0-1.63-.94l-.36-2.54a.5.5 0 0 0-.5-.42h-3.84a.5.5 0 0 0-.5.42l-.36 2.54c-.58.23-1.12.54-1.63.94l-2.39-.96a.5.5 0 0 0-.6.22L2.71 8.84a.5.5 0 0 0 .12.64l2.03 1.58-.04.94.04.94-2.03 1.58a.5.5 0 0 0-.12.64l1.92 3.32a.5.5 0 0 0 .6.22l2.39-.96c.5.4 1.05.72 1.63.94l.36 2.54a.5.5 0 0 0 .5.42h3.84a.5.5 0 0 0 .5-.42l.36-2.54c.58-.23 1.13-.54 1.63-.94l2.39.96a.5.5 0 0 0 .6-.22l1.92-3.32a.5.5 0 0 0-.12-.64l-2.03-1.58ZM12 15.5A3.5 3.5 0 1 1 12 8a3.5 3.5 0 0 1 0 7.5Z',
    },
    {
      chave: 'usuarios',
      label: 'Usuários',
      rota: 'usuarios',
      icone: 'M16 11c1.66 0 2.99-1.34 2.99-3S17.66 5 16 5c-1.66 0-3 1.34-3 3s1.34 3 3 3Zm-8 0c1.66 0 2.99-1.34 2.99-3S9.66 5 8 5C6.34 5 5 6.34 5 8s1.34 3 3 3Zm0 2c-2.33 0-7 1.17-7 3.5V19h14v-2.5c0-2.33-4.67-3.5-7-3.5Zm8 0c-.29 0-.62.02-.97.05 1.16.84 1.97 1.97 1.97 3.45V19h6v-2.5c0-2.33-4.67-3.5-7-3.5Z',
    },
  ];

  /** Só os menus liberados no perfil do usuário. */
  protected readonly menu = computed(() => this.todosMenus.filter((m) => this.authService.menus().includes(m.chave)));

  ngOnInit(): void {
    // Perfil pode ter mudado desde o login: relê os menus (erro 401 já leva ao login pelo interceptor)
    this.authService.atualizarSessao().subscribe({ error: () => undefined });
    this.sessao.iniciar();
  }

  ngOnDestroy(): void {
    this.sessao.parar();
  }

  protected continuarConectado(): void {
    this.sessao.continuar();
  }

  protected alternarMenu(): void {
    this.recolhido.update((v) => !v);
  }

  protected sair(): void {
    this.sessao.parar();
    this.authService.logout();
    void this.router.navigate(['/login']);
  }
}
