import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AvisoService } from '../servicos/aviso.service';
import { Cliente } from '../servicos/modelos';
import { mensagensDeErro } from '../servicos/erros';
import { OficinaService } from '../servicos/oficina.service';
import { CpfPipe, TelefonePipe } from './formatos';
import { ListaErros } from './lista-erros';

@Component({
  selector: 'app-clientes',
  imports: [RouterLink, CpfPipe, TelefonePipe, ListaErros],
  template: `
    <header class="cabecalho">
      <div>
        <h1>Clientes</h1>
        <p>{{ clientes().length }} cadastrado(s)</p>
      </div>
      <a class="botao" routerLink="/clientes/novo">Novo cliente</a>
    </header>
    <app-lista-erros [erros]="erros()" />

    <div class="cartao">
      <input #busca class="busca" type="search" placeholder="Buscar por nome ou CPF"
             aria-label="Buscar por nome ou CPF" (input)="termo.set(busca.value)">
      <div class="rolagem">
        <table>
          <thead><tr><th>Nome</th><th>CPF</th><th>Telefone</th><th>E-mail</th><th></th></tr></thead>
          <tbody>
            @for (c of filtrados(); track c.id) {
              <tr>
                <td><strong>{{ c.nome }}</strong></td>
                <td>{{ c.cpf | cpf }}</td>
                <td>{{ c.telefone | telefone }}</td>
                <td>{{ c.email }}</td>
                <td>
                  <div class="acoes">
                    <a class="botao pequeno" [routerLink]="['/clientes', c.id, 'veiculos']">Veículos</a>
                    <a class="botao secundario pequeno" [routerLink]="['/clientes', c.id, 'editar']">Editar</a>
                    <button class="perigo pequeno" (click)="excluir(c)">Excluir</button>
                  </div>
                </td>
              </tr>
            } @empty {
              <tr><td colspan="5" class="vazio">{{ carregando() ? 'Carregando...' : 'Nenhum cliente encontrado.' }}</td></tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `,
})
export class Clientes implements OnInit {
  private readonly servico = inject(OficinaService);
  private readonly avisos = inject(AvisoService);
  protected readonly clientes = signal<Cliente[]>([]);
  protected readonly termo = signal('');
  protected readonly carregando = signal(true);
  protected readonly erros = signal<string[]>([]);

  protected readonly filtrados = computed(() => {
    const termo = this.termo().trim().toLowerCase();
    const digitos = termo.replace(/\D/g, '');
    return this.clientes().filter(
      (c) => c.nome.toLowerCase().includes(termo) || (digitos !== '' && c.cpf.includes(digitos)),
    );
  });

  ngOnInit(): void {
    this.carregar();
  }

  excluir(cliente: Cliente): void {
    if (!confirm(`Excluir ${cliente.nome}?`)) return;
    this.erros.set([]);
    this.servico.excluirCliente(cliente.id).subscribe({
      next: () => {
        this.avisos.mostrar('Cliente excluído.');
        this.carregar();
      },
      error: (e) => this.erros.set(mensagensDeErro(e)),
    });
  }

  private carregar(): void {
    this.servico.listarClientes().subscribe({
      next: (lista) => {
        this.clientes.set(lista);
        this.carregando.set(false);
      },
      error: (e) => {
        this.carregando.set(false);
        this.erros.set(mensagensDeErro(e));
      },
    });
  }
}
