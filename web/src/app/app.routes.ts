import { Routes } from '@angular/router';
import { Login } from './paginas/login/login';
import { Painel } from './paginas/painel/painel';
import { authGuard } from './services/auth.guard';
import { menuGuard, telaInicialGuard } from './services/menu.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'painel' },
  { path: 'login', component: Login },
  { path: 'esqueci-senha', loadComponent: () => import('./paginas/esqueci-senha/esqueci-senha').then((m) => m.EsqueciSenha) },
  { path: 'redefinir-senha', loadComponent: () => import('./paginas/redefinir-senha/redefinir-senha').then((m) => m.RedefinirSenha) },
  {
    path: 'painel',
    component: Painel,
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', canActivate: [telaInicialGuard], children: [] },
      {
        path: 'dashboard',
        canActivate: [menuGuard('dashboard')],
        loadComponent: () => import('./paginas/dashboard/dashboard').then((m) => m.Dashboard),
      },
      {
        path: 'imoveis',
        canActivate: [menuGuard('imoveis')],
        loadComponent: () => import('./paginas/imoveis/imoveis').then((m) => m.Imoveis),
      },
      {
        path: 'imoveis/:id',
        canActivate: [menuGuard('imoveis')],
        loadComponent: () => import('./paginas/imovel-detalhe/imovel-detalhe').then((m) => m.ImovelDetalhe),
      },
      {
        path: 'importar-navegador',
        canActivate: [menuGuard('dashboard', 'imoveis')],
        loadComponent: () => import('./paginas/importar-navegador/importar-navegador').then((m) => m.ImportarNavegador),
      },
      {
        path: 'catalogo',
        canActivate: [menuGuard('catalogo')],
        loadComponent: () => import('./paginas/catalogo/catalogo').then((m) => m.Catalogo),
      },
      {
        path: 'sincronizacoes',
        canActivate: [menuGuard('sincronizacoes')],
        loadComponent: () => import('./paginas/sincronizacoes/sincronizacoes').then((m) => m.Sincronizacoes),
      },
      {
        path: 'configuracoes',
        canActivate: [menuGuard('configuracoes')],
        loadComponent: () => import('./paginas/configuracoes/configuracoes').then((m) => m.Configuracoes),
      },
      {
        path: 'usuarios',
        canActivate: [menuGuard('usuarios')],
        loadComponent: () => import('./paginas/usuarios/usuarios').then((m) => m.Usuarios),
      },
      { path: 'minha-conta', loadComponent: () => import('./paginas/minha-conta/minha-conta').then((m) => m.MinhaConta) },
    ],
  },
  { path: '**', redirectTo: 'painel' },
];
