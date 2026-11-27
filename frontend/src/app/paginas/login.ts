import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../servicos/auth.service';
import { mensagensDeErro } from '../servicos/erros';
import { ListaErros } from './lista-erros';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, ListaErros],
  template: `
    <div class="tela-login">
      <div class="caixa-login">
        <div class="marca">Oficina<span>Pro</span></div>
        <p>Gestão de clientes, veículos e serviços</p>
        <app-lista-erros [erros]="erros()" />
        <form [formGroup]="form" (ngSubmit)="entrar()">
          <label>Usuário <input formControlName="login" autocomplete="username"></label>
          <label>Senha <input type="password" formControlName="senha" autocomplete="current-password"></label>
          <button type="submit" [disabled]="enviando()">{{ enviando() ? 'Entrando...' : 'Entrar' }}</button>
        </form>
      </div>
    </div>
  `,
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  protected readonly erros = signal<string[]>([]);
  protected readonly enviando = signal(false);
  protected readonly form = inject(FormBuilder).nonNullable.group({ login: '', senha: '' });

  entrar(): void {
    this.erros.set([]);
    this.enviando.set(true);
    const { login, senha } = this.form.getRawValue();
    this.auth.entrar(login, senha).subscribe({
      next: () => this.router.navigate(['/inicio']),
      error: (e) => {
        this.enviando.set(false);
        this.erros.set(mensagensDeErro(e));
      },
    });
  }
}
