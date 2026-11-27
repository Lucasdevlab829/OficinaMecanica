import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './servicos/auth.service';
import { AvisoService } from './servicos/aviso.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    @if (auth.logado()) {
      <div class="layout">
        <nav class="lateral">
          <div class="marca">Oficina<span>Pro</span></div>
          <a routerLink="/inicio" routerLinkActive="ativo">Painel</a>
          <a routerLink="/clientes" routerLinkActive="ativo">Clientes</a>
          <a routerLink="/relatorio" routerLinkActive="ativo">Faturamento</a>
          <button class="secundario" (click)="auth.sair()">Sair</button>
        </nav>
        <main class="conteudo"><router-outlet /></main>
      </div>
    } @else {
      <router-outlet />
    }

    @if (avisos.mensagem(); as texto) {
      <div class="aviso" role="status">{{ texto }}</div>
    }
  `,
})
export class App {
  protected readonly auth = inject(AuthService);
  protected readonly avisos = inject(AvisoService);
}
