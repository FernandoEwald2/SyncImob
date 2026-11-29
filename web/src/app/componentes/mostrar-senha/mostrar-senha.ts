import { Component, input, signal } from '@angular/core';

/**
 * Botão de olho dentro do campo de senha: mostra ou esconde o que foi digitado.
 * Uso: <div class="campo-senha"><input #campo type="password" ... /><app-mostrar-senha [campo]="campo" /></div>
 */
@Component({
  selector: 'app-mostrar-senha',
  templateUrl: './mostrar-senha.html',
})
export class MostrarSenha {
  readonly campo = input.required<HTMLInputElement>();
  protected readonly visivel = signal(false);

  protected alternar(): void {
    const visivel = !this.visivel();
    this.visivel.set(visivel);
    this.campo().type = visivel ? 'text' : 'password';
    this.campo().focus();
  }
}
