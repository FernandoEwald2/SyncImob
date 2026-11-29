import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { MostrarSenha } from '../../componentes/mostrar-senha/mostrar-senha';

@Component({
  selector: 'app-login',
  imports: [MostrarSenha, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  private readonly formBuilder = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly form = this.formBuilder.nonNullable.group({
    login: ['', [Validators.required]],
    senha: ['', [Validators.required]],
  });

  protected readonly enviando = signal(false);
  protected readonly erro = signal('');

  constructor() {
    if (this.authService.isAuthenticated()) {
      void this.router.navigateByUrl(this.destino());
    }
  }

  /** Só volta para telas do próprio painel. */
  private destino(): string {
    const voltarPara = this.route.snapshot.queryParamMap.get('voltarPara') ?? '';
    return voltarPara.startsWith('/painel') ? voltarPara : '/painel';
  }

  protected entrar(): void {
    this.erro.set('');
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.enviando.set(true);
    this.authService.entrar(this.form.getRawValue()).subscribe({
      next: () => {
        this.enviando.set(false);
        void this.router.navigateByUrl(this.destino());
      },
      error: (mensagem: string) => {
        this.enviando.set(false);
        this.erro.set(mensagem);
      },
    });
  }
}
