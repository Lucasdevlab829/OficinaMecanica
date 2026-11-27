import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { Cliente, NOMES_STATUS, Ordem, StatusOrdem, VeiculoResumo } from '../servicos/modelos';
import { mensagensDeErro } from '../servicos/erros';
import { OficinaService } from '../servicos/oficina.service';
import { ListaErros } from './lista-erros';

@Component({
  selector: 'app-inicio',
  imports: [RouterLink, CurrencyPipe, DatePipe, ListaErros],
  template: `
    <header class="cabecalho">
      <div>
        <h1>Painel</h1>
        <p>Visão geral da oficina</p>
      </div>
      <a class="botao" routerLink="/clientes/novo">Novo cliente</a>
    </header>
    <app-lista-erros [erros]="erros()" />

    <div class="grade">
      <div class="indicador"><small>Clientes</small><strong>{{ clientes().length }}</strong></div>
      <div class="indicador"><small>Veículos</small><strong>{{ veiculos().length }}</strong></div>
      <div class="indicador"><small>Ordens pendentes</small><strong>{{ pendentes() }}</strong></div>
      <div class="indicador">
        <small>Faturamento total</small><strong>{{ faturamento() | currency: 'BRL' }}</strong>
      </div>
    </div>

    <div class="cartao">
      <h2>Ordens por status</h2>
      @for (item of porStatus(); track item.status) {
        <div class="linha-status">
          <span class="selo" [class]="'selo ' + item.status">{{ item.nome }}</span>
          <div class="barra"><div [style.width.%]="item.percentual"></div></div>
          <strong class="numero">{{ item.quantidade }}</strong>
        </div>
      }
    </div>

    <div class="cartao rolagem">
      <h2>Últimas ordens de serviço</h2>
      <table>
        <thead>
          <tr><th>Abertura</th><th>Cliente</th><th>Placa</th><th>Serviço</th><th>Status</th><th class="numero">Total</th></tr>
        </thead>
        <tbody>
          @for (linha of recentes(); track linha.ordem.id) {
            <tr>
              <td>{{ linha.ordem.dataAbertura | date: 'dd/MM/yyyy' }}</td>
              <td><a [routerLink]="['/clientes', linha.clienteId, 'veiculos']">{{ linha.cliente }}</a></td>
              <td>{{ linha.placa }}</td>
              <td>{{ linha.ordem.descricao }}</td>
              <td><span [class]="'selo ' + linha.ordem.status">{{ nomes[linha.ordem.status] }}</span></td>
              <td class="numero">{{ linha.ordem.valorTotal | currency: 'BRL' }}</td>
            </tr>
          } @empty {
            <tr><td colspan="6" class="vazio">Nenhuma ordem de serviço.</td></tr>
          }
        </tbody>
      </table>
    </div>
  `,
})
export class Inicio implements OnInit {
  private readonly servico = inject(OficinaService);
  protected readonly nomes = NOMES_STATUS;
  protected readonly clientes = signal<Cliente[]>([]);
  protected readonly veiculos = signal<VeiculoResumo[]>([]);
  protected readonly ordens = signal<Ordem[]>([]);
  protected readonly faturamento = signal(0);
  protected readonly erros = signal<string[]>([]);

  protected readonly pendentes = computed(() =>
    this.ordens().filter((o) => o.status === 'Aberta' || o.status === 'EmAndamento').length,
  );

  protected readonly porStatus = computed(() => {
    const ordens = this.ordens();
    return (Object.keys(NOMES_STATUS) as StatusOrdem[]).map((status) => {
      const quantidade = ordens.filter((o) => o.status === status).length;
      return {
        status,
        nome: NOMES_STATUS[status],
        quantidade,
        percentual: ordens.length ? (quantidade / ordens.length) * 100 : 0,
      };
    });
  });

  protected readonly recentes = computed(() =>
    this.ordens().slice(0, 6).map((ordem) => {
      const veiculo = this.veiculos().find((v) => v.id === ordem.veiculoId);
      const cliente = this.clientes().find((c) => c.id === veiculo?.clienteId);
      return { ordem, placa: veiculo?.placa ?? '', cliente: cliente?.nome ?? '', clienteId: cliente?.id ?? 0 };
    }),
  );

  ngOnInit(): void {
    forkJoin({
      clientes: this.servico.listarClientes(),
      veiculos: this.servico.listarTodosVeiculos(),
      ordens: this.servico.listarOrdens(),
      relatorio: this.servico.faturamento('', ''),
    }).subscribe({
      next: (r) => {
        this.clientes.set(r.clientes);
        this.veiculos.set(r.veiculos);
        this.ordens.set(r.ordens);
        this.faturamento.set(r.relatorio.faturamento);
      },
      error: (e) => this.erros.set(mensagensDeErro(e)),
    });
  }
}
