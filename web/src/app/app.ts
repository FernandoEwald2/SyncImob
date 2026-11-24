import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { LoadingGlobal } from './componentes/loading-global/loading-global';
import { Mensagens } from './componentes/mensagens/mensagens';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, LoadingGlobal, Mensagens],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {}
