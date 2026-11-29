import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { ApiService } from './api.service';
import { md5 } from './md5';
import { ChaveMenu, Sessao } from '../models/usuario';

type LoginPayload = { login: string; senha: string };
type LoginResponse = { token: string; nome: string; expiraEm: string; perfil: string; menus: ChaveMenu[] };

/** Rota de cada menu, na ordem do painel (a primeira liberada é a tela inicial do usuário). */
export const ROTAS_MENU: Record<ChaveMenu, string> = {
  dashboard: '/painel/dashboard',
  imoveis: '/painel/imoveis',
  catalogo: '/painel/catalogo',
  sincronizacoes: '/painel/sincronizacoes',
  configuracoes: '/painel/configuracoes',
  usuarios: '/painel/usuarios',
};

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = inject(ApiService);
  private readonly tokenKey = 'auth_token';
  private readonly nomeKey = 'auth_nome';
  private readonly expiraKey = 'auth_expira';
  private readonly perfilKey = 'auth_perfil';
  private readonly menusKey = 'auth_menus';
  private readonly loginKey = 'auth_login';

  readonly nomeUsuario = signal(localStorage.getItem(this.nomeKey) ?? '');
  readonly perfil = signal(localStorage.getItem(this.perfilKey) ?? '');
  readonly login = signal(localStorage.getItem(this.loginKey) ?? '');
  readonly menus = signal<ChaveMenu[]>(this.lerMenus());

  /** Tela inicial: o primeiro menu liberado (ou Minha conta, se o perfil não tiver nenhum). */
  readonly rotaInicial = computed(() => {
    const primeiro = (Object.keys(ROTAS_MENU) as ChaveMenu[]).find((m) => this.menus().includes(m));
    return primeiro ? ROTAS_MENU[primeiro] : '/painel/minha-conta';
  });

  entrar(payload: LoginPayload): Observable<LoginResponse> {
    // A senha sai do navegador em MD5: não aparece digitada nas ferramentas do navegador nem em logs.
    return this.api.post<LoginResponse>('Auth/login', { login: payload.login, senha: md5(payload.senha) }).pipe(
      tap((r) => {
        localStorage.setItem(this.tokenKey, r.token);
        localStorage.setItem(this.expiraKey, r.expiraEm);
        this.guardarSessao({ nome: r.nome, login: payload.login, perfil: r.perfil, menus: r.menus });
      })
    );
  }

  /** Relê perfil e menus na API: uma mudança de perfil vale sem precisar sair e entrar de novo. */
  atualizarSessao(): Observable<Sessao> {
    return this.api.get<Sessao>('Auth/eu').pipe(tap((s) => this.guardarSessao(s)));
  }

  temMenu(...menus: ChaveMenu[]): boolean {
    return menus.some((m) => this.menus().includes(m));
  }

  alterarSenha(senhaAtual: string, novaSenha: string): Observable<void> {
    return this.api.post<void>('Auth/alterar-senha', { senhaAtual: md5(senhaAtual), novaSenha: md5(novaSenha) });
  }

  logout(): void {
    for (const chave of [this.tokenKey, this.nomeKey, this.expiraKey, this.perfilKey, this.menusKey, this.loginKey]) {
      localStorage.removeItem(chave);
    }
    this.nomeUsuario.set('');
    this.perfil.set('');
    this.login.set('');
    this.menus.set([]);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  isAuthenticated(): boolean {
    const expira = localStorage.getItem(this.expiraKey);
    if (!this.getToken() || !expira) return false;
    return new Date(expira).getTime() > Date.now();
  }

  private guardarSessao(s: Sessao): void {
    localStorage.setItem(this.nomeKey, s.nome);
    localStorage.setItem(this.perfilKey, s.perfil);
    localStorage.setItem(this.menusKey, JSON.stringify(s.menus));
    localStorage.setItem(this.loginKey, s.login.trim().toLowerCase());
    this.nomeUsuario.set(s.nome);
    this.perfil.set(s.perfil);
    this.login.set(s.login.trim().toLowerCase());
    this.menus.set(s.menus);
  }

  private lerMenus(): ChaveMenu[] {
    try {
      const salvo = JSON.parse(localStorage.getItem(this.menusKey) ?? '[]');
      return Array.isArray(salvo) ? salvo : [];
    } catch {
      return [];
    }
  }
}
