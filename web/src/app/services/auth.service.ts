import { Injectable, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { ApiService } from './api.service';

type LoginPayload = { login: string; senha: string };
type LoginResponse = { token: string; nome: string; expiraEm: string };

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = inject(ApiService);
  private readonly tokenKey = 'auth_token';
  private readonly nomeKey = 'auth_nome';
  private readonly expiraKey = 'auth_expira';

  readonly nomeUsuario = signal(localStorage.getItem(this.nomeKey) ?? '');

  login(payload: LoginPayload): Observable<LoginResponse> {
    return this.api.post<LoginResponse>('Auth/login', payload).pipe(
      tap((r) => {
        localStorage.setItem(this.tokenKey, r.token);
        localStorage.setItem(this.nomeKey, r.nome);
        localStorage.setItem(this.expiraKey, r.expiraEm);
        this.nomeUsuario.set(r.nome);
      })
    );
  }

  alterarSenha(senhaAtual: string, novaSenha: string): Observable<void> {
    return this.api.post<void>('Auth/alterar-senha', { senhaAtual, novaSenha });
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.nomeKey);
    localStorage.removeItem(this.expiraKey);
    this.nomeUsuario.set('');
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  isAuthenticated(): boolean {
    const expira = localStorage.getItem(this.expiraKey);
    if (!this.getToken() || !expira) return false;
    return new Date(expira).getTime() > Date.now();
  }
}
