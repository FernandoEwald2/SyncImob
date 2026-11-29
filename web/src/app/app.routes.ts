import { Routes } from '@angular/router';
import { Login } from './paginas/login/login';
import { Painel } from './paginas/painel/painel';
import { authGuard } from './services/auth.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'painel' },
  { path: 'login', component: Login },
  {
    path: 'painel',
    component: Painel,
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', loadComponent: () => import('./paginas/dashboard/dashboard').then((m) => m.Dashboard) },
      { path: 'imoveis', loadComponent: () => import('./paginas/imoveis/imoveis').then((m) => m.Imoveis) },
      { path: 'imoveis/:id', loadComponent: () => import('./paginas/imovel-detalhe/imovel-detalhe').then((m) => m.ImovelDetalhe) },
      {
        path: 'importar-navegador',
        loadComponent: () => import('./paginas/importar-navegador/importar-navegador').then((m) => m.ImportarNavegador),
      },
      { path: 'catalogo', loadComponent: () => import('./paginas/catalogo/catalogo').then((m) => m.Catalogo) },
      { path: 'sincronizacoes', loadComponent: () => import('./paginas/sincronizacoes/sincronizacoes').then((m) => m.Sincronizacoes) },
      { path: 'configuracoes', loadComponent: () => import('./paginas/configuracoes/configuracoes').then((m) => m.Configuracoes) },
    ],
  },
  { path: '**', redirectTo: 'painel' },
];
