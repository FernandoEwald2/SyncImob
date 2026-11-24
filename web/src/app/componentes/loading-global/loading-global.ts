import { Component, inject } from '@angular/core';
import { LoadingService } from '../../services/loading.service';

/** Barra fina no topo da tela enquanto há requisições em andamento. */
@Component({
  selector: 'app-loading-global',
  templateUrl: './loading-global.html',
  styleUrl: './loading-global.scss',
})
export class LoadingGlobal {
  protected readonly loading = inject(LoadingService);
}
