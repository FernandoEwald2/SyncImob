import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

type Params = Record<string, string | number | boolean | null | undefined>;

/**
 * Acesso à API. Todos os erros viram uma mensagem (string) pronta para exibir.
 */
@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api';

  get<T>(endpoint: string, params?: Params): Observable<T> {
    return this.http
      .get<T>(this.buildUrl(endpoint), { params: this.buildParams(params) })
      .pipe(catchError((error) => this.handleError(error)));
  }

  post<T>(endpoint: string, body: unknown = {}): Observable<T> {
    return this.http.post<T>(this.buildUrl(endpoint), body).pipe(catchError((error) => this.handleError(error)));
  }

  put<T>(endpoint: string, body: unknown): Observable<T> {
    return this.http.put<T>(this.buildUrl(endpoint), body).pipe(catchError((error) => this.handleError(error)));
  }

  delete<T>(endpoint: string): Observable<T> {
    return this.http.delete<T>(this.buildUrl(endpoint)).pipe(catchError((error) => this.handleError(error)));
  }

  private buildUrl(endpoint: string): string {
    return `${this.baseUrl}/${endpoint.replace(/^\/+/, '')}`;
  }

  /** Remove parâmetros vazios para não poluir a query string. */
  private buildParams(params?: Params): HttpParams {
    let httpParams = new HttpParams();
    for (const [chave, valor] of Object.entries(params ?? {})) {
      if (valor !== null && valor !== undefined && valor !== '') {
        httpParams = httpParams.set(chave, String(valor));
      }
    }
    return httpParams;
  }

  private handleError(error: HttpErrorResponse) {
    const backendMessage = this.extractBackendMessage(error);
    let msg: string;

    switch (error.status) {
      case 0:
        msg = 'Não foi possível conectar ao servidor.';
        break;
      case 400:
        msg = backendMessage || 'Requisição inválida.';
        break;
      case 401:
        msg = backendMessage || 'Sessão expirada. Faça login novamente.';
        break;
      case 403:
        msg = backendMessage || 'Acesso proibido.';
        break;
      case 404:
        msg = backendMessage || 'Recurso não encontrado.';
        break;
      case 502:
      case 503:
      case 504:
        // Servidor reiniciando (atualização) ou fora do ar: a resposta vem em HTML, não serve para mostrar
        msg = 'O servidor está indisponível ou reiniciando. Tente de novo em alguns segundos.';
        break;
      default:
        msg = backendMessage || `Erro ${error.status}: ${error.message}`;
    }

    return throwError(() => msg);
  }

  private extractBackendMessage(error: HttpErrorResponse): string | null {
    const corpo = error.error;
    if (!corpo) return null;
    // Página HTML de erro (nginx, Cloudflare) não é mensagem para o usuário
    if (typeof corpo === 'string') return corpo.trimStart().startsWith('<') ? null : corpo;
    if (typeof corpo.message === 'string') return corpo.message;

    // Erros de validação do ASP.NET ({ errors: { Campo: ["msg"] } })
    if (corpo.errors && typeof corpo.errors === 'object') {
      const mensagens = Object.values(corpo.errors as Record<string, string[]>).flat();
      if (mensagens.length) return mensagens.join(' ');
    }
    if (typeof corpo.title === 'string') return corpo.title;
    return null;
  }
}
