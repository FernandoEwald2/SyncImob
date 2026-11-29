import { Injectable, NgZone, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';

/** Eventos que contam como "usando o painel". */
const EVENTOS_ATIVIDADE = ['pointerdown', 'pointermove', 'keydown', 'wheel', 'touchstart', 'scroll'] as const;
/** Não renova mais de uma vez por minuto, mesmo com o mouse mexendo sem parar. */
const RENOVAR_A_CADA_MS = 60_000;
/** Mostra o aviso quando falta isto para sair. */
const AVISAR_COM_MS = 60_000;
const VERIFICAR_A_CADA_MS = 1_000;

/**
 * Encerra a sessão depois de um tempo sem uso (15 min por padrão, SESSAO_MINUTOS na API).
 *
 * Cada token vale só esse tempo. Enquanto há atividade (mouse, teclado, toque), o token é trocado por
 * um novo no máximo uma vez por minuto; parado, ninguém renova e ele vence. No último minuto aparece um
 * aviso com contagem regressiva. Várias abas abertas dividem o mesmo token (localStorage), então usar
 * qualquer uma delas mantém todas conectadas.
 */
@Injectable({ providedIn: 'root' })
export class SessaoInativaService {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly zone = inject(NgZone);

  /** Segundos até sair quando estiver no último minuto; null fora do aviso. */
  readonly segundosRestantes = signal<number | null>(null);

  private ativo = false;
  private houveAtividade = false;
  private renovando = false;
  private relogio?: ReturnType<typeof setInterval>;
  private readonly aoAgir = (): void => {
    this.houveAtividade = true;
  };

  iniciar(): void {
    if (this.ativo) return;
    this.ativo = true;
    this.houveAtividade = false;
    this.zone.runOutsideAngular(() => {
      for (const evento of EVENTOS_ATIVIDADE) document.addEventListener(evento, this.aoAgir, { passive: true, capture: true });
      this.relogio = setInterval(() => this.verificar(), VERIFICAR_A_CADA_MS);
    });
    this.verificar();
  }

  parar(): void {
    if (!this.ativo) return;
    this.ativo = false;
    for (const evento of EVENTOS_ATIVIDADE) document.removeEventListener(evento, this.aoAgir, { capture: true });
    clearInterval(this.relogio);
    this.segundosRestantes.set(null);
  }

  /** Botão "Continuar conectado" do aviso. */
  continuar(): void {
    this.houveAtividade = true;
    this.verificar();
  }

  private verificar(): void {
    const restante = this.auth.restanteMs();
    if (restante <= 0) {
      this.encerrar();
      return;
    }

    // Token emitido há mais de 1 min e o usuário mexeu desde então: troca por um novo
    const idadeDoToken = this.auth.validadeMs() - restante;
    if (this.houveAtividade && idadeDoToken >= RENOVAR_A_CADA_MS && !this.renovando) {
      this.houveAtividade = false;
      this.renovando = true;
      this.auth.renovar().subscribe({
        next: () => {
          this.renovando = false;
          this.segundosRestantes.set(null);
        },
        // 401 (desativado ou já vencido) cai no interceptor, que leva ao login; falha de rede tenta de novo
        error: () => {
          this.renovando = false;
          this.houveAtividade = true;
        },
      });
    }

    this.segundosRestantes.set(restante <= AVISAR_COM_MS ? Math.ceil(restante / 1000) : null);
  }

  private encerrar(): void {
    this.parar();
    this.auth.logout();
    void this.router.navigate(['/login'], { queryParams: { motivo: 'inatividade' } });
  }
}
