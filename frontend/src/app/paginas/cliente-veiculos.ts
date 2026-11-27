import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { AvisoService } from '../servicos/aviso.service';
import { Cliente, NOMES_STATUS, Ordem, StatusOrdem, Veiculo } from '../servicos/modelos';
import { mensagensDeErro } from '../servicos/erros';
import { OficinaService } from '../servicos/oficina.service';
import { CpfPipe, TelefonePipe } from './formatos';
import { ListaErros } from './lista-erros';

@Component({
  selector: 'app-cliente-veiculos',
  imports: [ReactiveFormsModule, RouterLink, CurrencyPipe, DatePipe, CpfPipe, TelefonePipe, ListaErros],
  template: `
    <p><a routerLink="/clientes">← Voltar para clientes</a></p>
    <header class="cabecalho">
      <div>
        <h1>{{ cliente()?.nome }}</h1>
        @if (cliente(); as c) {
          <p>CPF {{ c.cpf | cpf }} · {{ c.telefone | telefone }} · {{ c.email }}</p>
        }
      </div>
      <button (click)="abrirVeiculo()">Novo veículo</button>
    </header>
    <app-lista-erros [erros]="erros()" />

    @if (veiculoEmEdicao() !== null) {
      <div class="cartao">
        <h2>{{ veiculoEmEdicao() ? 'Editar veículo' : 'Novo veículo' }}</h2>
        <form [formGroup]="formVeiculo" (ngSubmit)="salvarVeiculo()">
          <div class="campos">
            <label>Placa <input formControlName="placa" placeholder="ABC1D23" maxlength="8"></label>
            <label>Marca <input formControlName="marca" maxlength="50"></label>
            <label>Modelo <input formControlName="modelo" maxlength="50"></label>
            <label>Ano <input type="number" formControlName="ano"></label>
          </div>
          <button type="submit">Salvar veículo</button>
          <button type="button" class="secundario" (click)="veiculoEmEdicao.set(null)">Cancelar</button>
        </form>
      </div>
    }

    @for (v of veiculos(); track v.id) {
      <section class="cartao">
        <header class="cabecalho">
          <div>
            <h2>{{ v.marca }} {{ v.modelo }} ({{ v.ano }})</h2>
            <p>Placa <strong>{{ v.placa }}</strong></p>
          </div>
          <div class="acoes">
            <button class="pequeno" (click)="abrirOrdem(v.id)">Nova ordem</button>
            <button class="secundario pequeno" (click)="abrirVeiculo(v)">Editar</button>
            <button class="perigo pequeno" (click)="excluirVeiculo(v)">Excluir</button>
          </div>
        </header>

        @if (ordemEmEdicao()?.veiculoId === v.id) {
          <form [formGroup]="formOrdem" (ngSubmit)="salvarOrdem()">
            <div class="campos">
              <label class="largo">Descrição do serviço <input formControlName="descricao" maxlength="500"></label>
              <label>Mão de obra (R$) <input type="number" step="0.01" formControlName="valorMaoDeObra"></label>
              <label>Peças (R$) <input type="number" step="0.01" formControlName="valorPecas"></label>
              <label>Status
                <select formControlName="status">
                  @for (s of listaStatus; track s) {
                    <option [value]="s">{{ nomes[s] }}</option>
                  }
                </select>
              </label>
            </div>
            <p>
              <button type="submit">Salvar ordem</button>
              <button type="button" class="secundario" (click)="ordemEmEdicao.set(null)">Cancelar</button>
            </p>
          </form>
        }

        <div class="rolagem">
          <table>
            <thead>
              <tr><th>Abertura</th><th>Serviço</th><th>Status</th><th class="numero">Total</th><th></th></tr>
            </thead>
            <tbody>
              @for (o of v.ordens; track o.id) {
                <tr>
                  <td>{{ o.dataAbertura | date: 'dd/MM/yyyy' }}</td>
                  <td>{{ o.descricao }}</td>
                  <td><span [class]="'selo ' + o.status">{{ nomes[o.status] }}</span></td>
                  <td class="numero">{{ o.valorTotal | currency: 'BRL' }}</td>
                  <td>
                    @if (o.status !== 'Concluida') {
                      <div class="acoes">
                        @if (o.status !== 'Cancelada') {
                          <button class="pequeno" (click)="concluir(o)">Concluir</button>
                        }
                        <button class="secundario pequeno" (click)="abrirOrdem(v.id, o)">Editar</button>
                        <button class="perigo pequeno" (click)="excluirOrdem(o)">Excluir</button>
                      </div>
                    }
                  </td>
                </tr>
              } @empty {
                <tr><td colspan="5" class="vazio">Sem ordens de serviço.</td></tr>
              }
            </tbody>
          </table>
        </div>
      </section>
    } @empty {
      <div class="cartao vazio">Nenhum veículo cadastrado.</div>
    }
  `,
})
export class ClienteVeiculos implements OnInit {
  readonly id = input.required<string>();

  private readonly servico = inject(OficinaService);
  private readonly avisos = inject(AvisoService);
  private readonly fb = inject(FormBuilder).nonNullable;

  protected readonly nomes = NOMES_STATUS;
  protected readonly listaStatus = Object.keys(NOMES_STATUS) as StatusOrdem[];
  protected readonly cliente = signal<Cliente | null>(null);
  protected readonly veiculos = signal<Veiculo[]>([]);
  protected readonly erros = signal<string[]>([]);

  /** null = formulário fechado; 0 = novo; outro valor = id em edição. */
  protected readonly veiculoEmEdicao = signal<number | null>(null);
  protected readonly ordemEmEdicao = signal<{ veiculoId: number; ordemId: number } | null>(null);

  protected readonly formVeiculo = this.fb.group({
    placa: '', marca: '', modelo: '', ano: new Date().getFullYear(),
  });

  protected readonly formOrdem = this.fb.group({
    descricao: '', valorMaoDeObra: 0, valorPecas: 0, status: 'Aberta' as StatusOrdem,
  });

  ngOnInit(): void {
    this.servico.obterCliente(this.id()).subscribe({
      next: (c) => this.cliente.set(c),
      error: (e) => this.erros.set(mensagensDeErro(e)),
    });
    this.carregar();
  }

  abrirVeiculo(veiculo?: Veiculo): void {
    this.erros.set([]);
    this.ordemEmEdicao.set(null);
    this.formVeiculo.reset();
    if (veiculo) this.formVeiculo.patchValue(veiculo);
    this.veiculoEmEdicao.set(veiculo?.id ?? 0);
  }

  salvarVeiculo(): void {
    const form = this.formVeiculo.getRawValue();
    // Campo numérico vazio vira 0, para a API devolver a mensagem de ano inválido
    const dados = { ...form, ano: Number(form.ano), clienteId: Number(this.id()) };
    const id = this.veiculoEmEdicao();
    const operacao: Observable<unknown> = id
      ? this.servico.atualizarVeiculo(id, dados)
      : this.servico.criarVeiculo(dados);
    this.executar(operacao, 'Veículo salvo.');
  }

  excluirVeiculo(veiculo: Veiculo): void {
    if (!confirm(`Excluir o veículo ${veiculo.placa}?`)) return;
    this.executar(this.servico.excluirVeiculo(veiculo.id), 'Veículo excluído.');
  }

  abrirOrdem(veiculoId: number, ordem?: Ordem): void {
    this.erros.set([]);
    this.veiculoEmEdicao.set(null);
    this.formOrdem.reset();
    if (ordem) this.formOrdem.patchValue(ordem);
    this.ordemEmEdicao.set({ veiculoId, ordemId: ordem?.id ?? 0 });
  }

  salvarOrdem(): void {
    const edicao = this.ordemEmEdicao();
    if (!edicao) return;
    const form = this.formOrdem.getRawValue();
    const dados = {
      ...form,
      valorMaoDeObra: Number(form.valorMaoDeObra),
      valorPecas: Number(form.valorPecas),
      veiculoId: edicao.veiculoId,
    };
    const operacao: Observable<unknown> = edicao.ordemId
      ? this.servico.atualizarOrdem(edicao.ordemId, dados)
      : this.servico.criarOrdem(dados);
    this.executar(operacao, 'Ordem de serviço salva.');
  }

  concluir(ordem: Ordem): void {
    if (!confirm('Concluir a ordem? Depois disso ela não poderá ser alterada.')) return;
    this.executar(
      this.servico.atualizarOrdem(ordem.id, {
        descricao: ordem.descricao,
        valorMaoDeObra: ordem.valorMaoDeObra,
        valorPecas: ordem.valorPecas,
        status: 'Concluida',
        veiculoId: ordem.veiculoId,
      }),
      'Ordem concluída.',
    );
  }

  excluirOrdem(ordem: Ordem): void {
    if (!confirm('Excluir esta ordem de serviço?')) return;
    this.executar(this.servico.excluirOrdem(ordem.id), 'Ordem excluída.');
  }

  /** Executa uma operação de escrita, mostra o resultado e recarrega a tela. */
  private executar(operacao: Observable<unknown>, mensagem: string): void {
    this.erros.set([]);
    operacao.subscribe({
      next: () => {
        this.veiculoEmEdicao.set(null);
        this.ordemEmEdicao.set(null);
        this.avisos.mostrar(mensagem);
        this.carregar();
      },
      error: (e) => {
        this.erros.set(mensagensDeErro(e));
        window.scrollTo({ top: 0, behavior: 'smooth' });
      },
    });
  }

  private carregar(): void {
    this.servico.listarVeiculos(this.id()).subscribe({
      next: (lista) => this.veiculos.set(lista),
      error: (e) => this.erros.set(mensagensDeErro(e)),
    });
  }
}
