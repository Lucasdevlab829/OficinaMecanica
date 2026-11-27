import { Routes } from '@angular/router';
import { autenticadoGuard } from './guardas/autenticado.guard';
import { ClienteForm } from './paginas/cliente-form';
import { ClienteVeiculos } from './paginas/cliente-veiculos';
import { Clientes } from './paginas/clientes';
import { Inicio } from './paginas/inicio';
import { Login } from './paginas/login';
import { Relatorio } from './paginas/relatorio';

export const rotas: Routes = [
  { path: 'login', component: Login, title: 'Entrar | OficinaPro' },
  {
    path: '',
    canActivateChild: [autenticadoGuard],
    children: [
      { path: 'inicio', component: Inicio, title: 'Painel | OficinaPro' },
      { path: 'clientes', component: Clientes, title: 'Clientes | OficinaPro' },
      { path: 'clientes/novo', component: ClienteForm, title: 'Novo cliente | OficinaPro' },
      { path: 'clientes/:id/editar', component: ClienteForm, title: 'Editar cliente | OficinaPro' },
      { path: 'clientes/:id/veiculos', component: ClienteVeiculos, title: 'Veículos | OficinaPro' },
      { path: 'relatorio', component: Relatorio, title: 'Faturamento | OficinaPro' },
      { path: '', pathMatch: 'full', redirectTo: 'inicio' },
    ],
  },
  { path: '**', redirectTo: '' },
];
