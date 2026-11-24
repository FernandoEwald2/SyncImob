import { Component, inject } from '@angular/core';
import { MensagemService } from '../../services/mensagem.service';

@Component({
  selector: 'app-mensagens',
  templateUrl: './mensagens.html',
  styleUrl: './mensagens.scss',
})
export class Mensagens {
  protected readonly servico = inject(MensagemService);
}
