import { Component, computed, input } from '@angular/core';
import { StatusImovel } from '../../models/imovel';

const ROTULOS: Record<StatusImovel, { texto: string; classe: string }> = {
  Pendente: { texto: 'Pendente', classe: 'text-bg-warning' },
  Sincronizado: { texto: 'No catálogo', classe: 'text-bg-success' },
  Erro: { texto: 'Erro', classe: 'text-bg-danger' },
  RemovidoDoCatalogo: { texto: 'Fora do catálogo', classe: 'text-bg-secondary' },
  Ignorado: { texto: 'Ignorado', classe: 'text-bg-light border' },
};

@Component({
  selector: 'app-status-badge',
  template: `<span class="badge rounded-pill {{ info().classe }}">{{ info().texto }}</span>`,
})
export class StatusBadge {
  readonly status = input.required<StatusImovel>();
  protected readonly info = computed(() => ROTULOS[this.status()] ?? { texto: this.status(), classe: 'text-bg-light' });
}
