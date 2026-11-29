import { Component, OnInit, inject, signal } from '@angular/core';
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
export class MinhaConta implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly mensagens = inject(MensagemService);

  protected readonly perfil = this.auth.perfil;
  protected readonly login = this.auth.login;
  protected readonly salvando = signal(false);
  protected readonly salvandoDados = signal(false);

  protected readonly formDados = this.fb.nonNullable.group({
    nome: ['', [Validators.required, Validators.maxLength(150)]],
    email: ['', [Validators.email, Validators.maxLength(255)]],
  });

  ngOnInit(): void {
    this.formDados.reset({ nome: this.auth.nomeUsuario(), email: this.auth.email() ?? '' });
    // O e-mail não fica guardado no navegador: busca na API
    this.auth.atualizarSessao().subscribe({
      next: (s) => this.formDados.reset({ nome: s.nome, email: s.email ?? '' }),
      error: () => undefined,
    });
  }

  protected salvarDados(): void {
    if (this.formDados.invalid) {
      this.formDados.markAllAsTouched();
      return;
    }
    const { nome, email } = this.formDados.getRawValue();
    this.salvandoDados.set(true);
    this.auth.atualizarMeusDados(nome.trim(), email).subscribe({
      next: () => {
        this.salvandoDados.set(false);
        this.mensagens.sucesso('Dados salvos.');
      },
      error: (m: string) => {
        this.salvandoDados.set(false);
        this.mensagens.erro(m);
      },
    });
  }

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
