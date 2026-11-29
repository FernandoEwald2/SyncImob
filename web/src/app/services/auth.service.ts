import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient, HttpContext } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { ApiService } from './api.service';
import { md5 } from './md5';
import { SEM_CARREGANDO } from './loading.interceptor';
import { ChaveMenu, Sessao } from '../models/usuario';

type LoginPayload = { login: string; senha: string };
type LoginResponse = { token: string; nome: string; expiraEm: string; perfil: string; administrador: boolean; menus: ChaveMenu[] };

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
  private readonly http = inject(HttpClient);
  private readonly tokenKey = 'auth_token';
  private readonly nomeKey = 'auth_nome';
  private readonly expiraKey = 'auth_expira';
  private readonly perfilKey = 'auth_perfil';
  private readonly menusKey = 'auth_menus';
  private readonly loginKey = 'auth_login';
  private readonly administradorKey = 'auth_administrador';
  /** Validade de cada token, em minutos (o tempo de inatividade permitido). */
  private readonly minutosKey = 'auth_minutos';

  readonly nomeUsuario = signal(localStorage.getItem(this.nomeKey) ?? '');
  readonly perfil = signal(localStorage.getItem(this.perfilKey) ?? '');
  readonly login = signal(localStorage.getItem(this.loginKey) ?? '');
  /** E-mail do usuário logado (vem de Auth/eu; não fica guardado no navegador). */
  readonly email = signal<string | null>(null);
  readonly menus = signal<ChaveMenu[]>(this.lerMenus());
  /** Perfil Administrador: só ele ativa e desativa usuários (a API confere de novo). */
  readonly administrador = signal(localStorage.getItem(this.administradorKey) === 'true');

  /** Tela inicial: o primeiro menu liberado (ou Minha conta, se o perfil não tiver nenhum). */
  readonly rotaInicial = computed(() => {
    const primeiro = (Object.keys(ROTAS_MENU) as ChaveMenu[]).find((m) => this.menus().includes(m));
    return primeiro ? ROTAS_MENU[primeiro] : '/painel/minha-conta';
  });

  entrar(payload: LoginPayload): Observable<LoginResponse> {
    // A senha sai do navegador em MD5: não aparece digitada nas ferramentas do navegador nem em logs.
    return this.api.post<LoginResponse>('Auth/login', { login: payload.login, senha: md5(payload.senha) }).pipe(
      tap((r) => this.guardarToken(r, payload.login))
    );
  }

  /**
   * Troca o token por um novo enquanto o usuário está mexendo no painel. Sem uso, ninguém renova,
   * o token vence (15 min por padrão) e a API passa a recusar: a sessão termina.
   */
  renovar(): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>('/api/Auth/renovar', {}, { context: new HttpContext().set(SEM_CARREGANDO, true) })
      .pipe(tap((r) => this.guardarToken(r, this.login())));
  }

  /** Milissegundos até a sessão expirar (0 se já expirou). */
  restanteMs(): number {
    const expira = localStorage.getItem(this.expiraKey);
    if (!this.getToken() || !expira) return 0;
    return Math.max(0, new Date(expira).getTime() - Date.now());
  }

  /** Validade total de um token novo, em milissegundos. */
  validadeMs(): number {
    const minutos = Number(localStorage.getItem(this.minutosKey));
    return (Number.isFinite(minutos) && minutos > 0 ? minutos : 15) * 60_000;
  }

  /** Relê perfil e menus na API: uma mudança de perfil vale sem precisar sair e entrar de novo. */
  atualizarSessao(): Observable<Sessao> {
    return this.api.get<Sessao>('Auth/eu').pipe(tap((s) => this.guardarSessao(s)));
  }

  temMenu(...menus: ChaveMenu[]): boolean {
    return menus.some((m) => this.menus().includes(m));
  }

  /** Minha conta: nome e e-mail do próprio usuário. */
  atualizarMeusDados(nome: string, email: string): Observable<Sessao> {
    return this.api.put<Sessao>('Auth/meus-dados', { nome, email: email.trim() || null }).pipe(tap((s) => this.guardarSessao(s)));
  }

  /** "Esqueci minha senha": a API responde igual exista o e-mail ou não. */
  esqueciSenha(email: string): Observable<{ message: string }> {
    return this.api.post<{ message: string }>('Auth/esqueci-senha', { email });
  }

  verificarLinkSenha(token: string): Observable<{ nome: string }> {
    return this.api.post<{ nome: string }>('Auth/verificar-link-senha', { token });
  }

  redefinirSenha(token: string, novaSenha: string): Observable<void> {
    return this.api.post<void>('Auth/redefinir-senha', { token, novaSenha: md5(novaSenha) });
  }

  alterarSenha(senhaAtual: string, novaSenha: string): Observable<void> {
    return this.api.post<void>('Auth/alterar-senha', { senhaAtual: md5(senhaAtual), novaSenha: md5(novaSenha) });
  }

  logout(): void {
    for (const chave of [this.tokenKey, this.nomeKey, this.expiraKey, this.perfilKey, this.menusKey, this.loginKey, this.minutosKey, this.administradorKey]) {
      localStorage.removeItem(chave);
    }
    this.nomeUsuario.set('');
    this.perfil.set('');
    this.login.set('');
    this.email.set(null);
    this.administrador.set(false);
    this.menus.set([]);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  isAuthenticated(): boolean {
    return this.restanteMs() > 0;
  }

  private guardarToken(r: LoginResponse, login: string): void {
    localStorage.setItem(this.tokenKey, r.token);
    localStorage.setItem(this.expiraKey, r.expiraEm);
    localStorage.setItem(this.minutosKey, String(Math.round((new Date(r.expiraEm).getTime() - Date.now()) / 60_000)));
    this.guardarSessao({ nome: r.nome, login, perfil: r.perfil, administrador: r.administrador, menus: r.menus });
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
    if (s.email !== undefined) this.email.set(s.email);
    if (s.administrador !== undefined) {
      localStorage.setItem(this.administradorKey, String(s.administrador));
      this.administrador.set(s.administrador);
    }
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
