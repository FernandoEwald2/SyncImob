import { Component, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { MensagemService } from '../../services/mensagem.service';
import { MostrarSenha } from '../../componentes/mostrar-senha/mostrar-senha';

/** Dados do usuário logado e troca da própria senha. Aberta para todos os perfis. */
@Component({
  selector: 'app-minha-conta',
  imports: [MostrarSenha, ReactiveFormsModule],
  templateUrl: './minha-conta.html',
})
export class MinhaConta {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly mensagens = inject(MensagemService);

  protected readonly nome = this.auth.nomeUsuario;
  protected readonly perfil = this.auth.perfil;
  protected readonly salvando = signal(false);

  protected readonly form = this.fb.nonNullable.group(
    {
      senhaAtual: ['', Validators.required],
      novaSenha: ['', [Validators.required, Validators.minLength(6)]],
      confirmacao: ['', Validators.required],
    },
    { validators: (g: AbstractControl): ValidationErrors | null => (g.get('novaSenha')?.value === g.get('confirmacao')?.value ? null : { diferentes: true }) }
  );

  protected alterarSenha(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const { senhaAtual, novaSenha } = this.form.getRawValue();
    this.salvando.set(true);
    this.auth.alterarSenha(senhaAtual, novaSenha).subscribe({
      next: () => {
        this.salvando.set(false);
        this.form.reset();
        this.mensagens.sucesso('Senha alterada.');
      },
      error: (m: string) => {
        this.salvando.set(false);
        this.mensagens.erro(m);
      },
    });
  }
}
