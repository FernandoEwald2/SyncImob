import { Injectable, signal } from '@angular/core';

export type TipoMensagem = 'success' | 'danger' | 'warning' | 'info';
export interface Mensagem {
  id: number;
  tipo: TipoMensagem;
  texto: string;
}

/**
 * Avisos rápidos (toasts) exibidos no canto da tela.
 */
@Injectable({ providedIn: 'root' })
export class MensagemService {
  private proximoId = 1;
  readonly mensagens = signal<Mensagem[]>([]);

  sucesso(texto: string): void {
    this.mostrar('success', texto);
  }

  erro(texto: string): void {
    this.mostrar('danger', texto, 8000);
  }

  aviso(texto: string): void {
    this.mostrar('warning', texto, 8000);
  }

  fechar(id: number): void {
    this.mensagens.update((lista) => lista.filter((m) => m.id !== id));
  }

  private mostrar(tipo: TipoMensagem, texto: string, duracaoMs = 5000): void {
    const id = this.proximoId++;
    this.mensagens.update((lista) => [...lista, { id, tipo, texto }]);
    setTimeout(() => this.fechar(id), duracaoMs);
  }
}
