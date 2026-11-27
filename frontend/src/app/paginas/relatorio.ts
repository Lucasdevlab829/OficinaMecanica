import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RelatorioFaturamento } from '../servicos/modelos';
import { mensagensDeErro } from '../servicos/erros';
import { OficinaService } from '../servicos/oficina.service';
import { ListaErros } from './lista-erros';

@Component({
  selector: 'app-relatorio',
  imports: [ReactiveFormsModule, CurrencyPipe, ListaErros],
  template: `
    <header class="cabecalho">
      <div>
        <h1>Faturamento</h1>
        <p>Considera apenas ordens concluídas</p>
      </div>
      <button class="secundario nao-imprimir" (click)="imprimir()">Imprimir</button>
    </header>
    <app-lista-erros [erros]="erros()" />

    <div class="cartao nao-imprimir">
      <form class="filtros" [formGroup]="form" (ngSubmit)="buscar()">
        <label>Início <input type="date" formControlName="inicio"></label>
        <label>Fim <input type="date" formControlName="fim"></label>
        <button type="submit">Filtrar</button>
        <button type="button" class="secundario" (click)="limpar()">Limpar</button>
      </form>
    </div>

    @if (dados(); as r) {
      <div class="grade">
        <div class="indicador"><small>Faturamento</small><strong>{{ r.faturamento | currency: 'BRL' }}</strong></div>
        <div class="indicador"><small>Mão de obra</small><strong>{{ r.totalMaoDeObra | currency: 'BRL' }}</strong></div>
        <div class="indicador"><small>Peças</small><strong>{{ r.totalPecas | currency: 'BRL' }}</strong></div>
        <div class="indicador"><small>Ordens concluídas</small><strong>{{ r.quantidadeOrdens }}</strong></div>
        <div class="indicador"><small>Ticket médio</small><strong>{{ r.ticketMedio | currency: 'BRL' }}</strong></div>
      </div>
      <div class="cartao rolagem">
        <h2>Faturamento por cliente</h2>
        <table>
          <thead><tr><th>Cliente</th><th class="numero">Ordens</th><th>Participação</th><th class="numero">Total</th></tr></thead>
          <tbody>
            @for (linha of r.porCliente; track $index) {
              <tr>
                <td>{{ linha.cliente }}</td>
                <td class="numero">{{ linha.quantidade }}</td>
                <td><div class="barra"><div [style.width.%]="participacao(linha.total, r.faturamento)"></div></div></td>
                <td class="numero">{{ linha.total | currency: 'BRL' }}</td>
              </tr>
            } @empty {
              <tr><td colspan="4" class="vazio">Nenhuma ordem concluída no período.</td></tr>
            }
          </tbody>
        </table>
      </div>
    }
  `,
})
export class Relatorio implements OnInit {
  private readonly servico = inject(OficinaService);
  protected readonly dados = signal<RelatorioFaturamento | null>(null);
  protected readonly erros = signal<string[]>([]);
  protected readonly form = inject(FormBuilder).nonNullable.group({ inicio: '', fim: '' });

  ngOnInit(): void {
    this.buscar();
  }

  limpar(): void {
    this.form.reset();
    this.buscar();
  }

  imprimir(): void {
    window.print();
  }

  participacao(valor: number, total: number): number {
    return total ? (valor / total) * 100 : 0;
  }

  buscar(): void {
    this.erros.set([]);
    const { inicio, fim } = this.form.getRawValue();
    this.servico.faturamento(inicio ?? '', fim ?? '').subscribe({
      next: (r) => this.dados.set(r),
      error: (e) => {
        this.dados.set(null);
        this.erros.set(mensagensDeErro(e));
      },
    });
  }
}
