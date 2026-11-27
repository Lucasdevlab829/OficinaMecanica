import { Component, OnInit, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { AvisoService } from '../servicos/aviso.service';
import { mensagensDeErro } from '../servicos/erros';
import { OficinaService } from '../servicos/oficina.service';
import { ListaErros } from './lista-erros';

@Component({
  selector: 'app-cliente-form',
  imports: [ReactiveFormsModule, RouterLink, ListaErros],
  template: `
    <header class="cabecalho">
      <div>
        <h1>{{ id() ? 'Editar cliente' : 'Novo cliente' }}</h1>
        <p>Todos os campos são obrigatórios</p>
      </div>
    </header>
    <app-lista-erros [erros]="erros()" />
    <div class="cartao">
      <form [formGroup]="form" (ngSubmit)="salvar()">
        <div class="campos">
          <label class="largo">Nome completo <input formControlName="nome" maxlength="100"></label>
          <label>CPF <input formControlName="cpf" placeholder="000.000.000-00"></label>
          <label>Telefone <input formControlName="telefone" placeholder="(11) 90000-0000"></label>
          <label class="largo">E-mail <input formControlName="email" placeholder="nome&#64;email.com"></label>
        </div>
        <button type="submit">Salvar</button>
        <a class="botao secundario" routerLink="/clientes">Cancelar</a>
      </form>
    </div>
  `,
})
export class ClienteForm implements OnInit {
  /** Preenchido pela rota quando é uma edição. */
  readonly id = input<string>();

  private readonly servico = inject(OficinaService);
  private readonly router = inject(Router);
  private readonly avisos = inject(AvisoService);
  protected readonly erros = signal<string[]>([]);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    nome: '', cpf: '', telefone: '', email: '',
  });

  ngOnInit(): void {
    const id = this.id();
    if (id) {
      this.servico.obterCliente(id).subscribe({
        next: (cliente) => this.form.patchValue(cliente),
        error: (e) => this.erros.set(mensagensDeErro(e)),
      });
    }
  }

  salvar(): void {
    this.erros.set([]);
    const dados = this.form.getRawValue();
    const id = this.id();
    const operacao: Observable<unknown> = id
      ? this.servico.atualizarCliente(id, dados)
      : this.servico.criarCliente(dados);

    // A validação é feita pela API; os erros 400 aparecem na tela
    operacao.subscribe({
      next: () => {
        this.avisos.mostrar('Cliente salvo.');
        this.router.navigate(['/clientes']);
      },
      error: (e) => this.erros.set(mensagensDeErro(e)),
    });
  }
}
