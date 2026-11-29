import { Component, OnInit, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { MostrarSenha } from '../../componentes/mostrar-senha/mostrar-senha';

/**
 * Destino do link do e-mail: /redefinir-senha#token. O token fica depois do "#" (o navegador não envia essa parte
 * ao servidor, então não aparece em logs), é apagado da barra de endereço e enviado no corpo da requisição.
 */
@Component({
  selector: 'app-redefinir-senha',
  imports: [MostrarSenha, ReactiveFormsModule, RouterLink],
  templateUrl: './redefinir-senha.html',
  styleUrl: '../login/login.scss',
})
export class RedefinirSenha implements OnInit {
  private readonly auth = inject(AuthService);

  protected readonly situacao = signal<'verificando' | 'form' | 'invalido' | 'ok'>('verificando');
  protected readonly mensagem = signal('');
  protected readonly nome = signal('');
  protected readonly salvando = signal(false);
  protected readonly erro = signal('');
  private token = '';

  protected readonly form = inject(FormBuilder).nonNullable.group(
    {
      novaSenha: ['', [Validators.required, Validators.minLength(6)]],
      confirmacao: ['', Validators.required],
    },
    { validators: (g: AbstractControl): ValidationErrors | null => (g.get('novaSenha')?.value === g.get('confirmacao')?.value ? null : { diferentes: true }) }
  );

  ngOnInit(): void {
    this.token = location.hash.replace(/^#/, '');
    history.replaceState(null, '', location.pathname);

    if (!this.token) {
      this.invalido('Link incompleto. Abra o link exatamente como veio no e-mail.');
      return;
    }
    this.auth.verificarLinkSenha(this.token).subscribe({
      next: (r) => {
        this.nome.set(r.nome);
        this.situacao.set('form');
      },
      error: (m: string) => this.invalido(m),
    });
  }

  protected salvar(): void {
    this.erro.set('');
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.salvando.set(true);
    this.auth.redefinirSenha(this.token, this.form.getRawValue().novaSenha).subscribe({
      next: () => {
        this.salvando.set(false);
        this.form.reset();
        this.auth.logout(); // a troca encerra as sessões abertas, inclusive uma neste navegador
        this.situacao.set('ok');
      },
      error: (m: string) => {
        this.salvando.set(false);
        this.erro.set(m);
      },
    });
  }

  private invalido(mensagem: string): void {
    this.mensagem.set(mensagem);
    this.situacao.set('invalido');
  }
}
