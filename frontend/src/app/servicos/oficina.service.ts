import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { API_URL } from './api';
import {
  Cliente, ClienteEntrada, Ordem, OrdemEntrada, RelatorioFaturamento,
  Veiculo, VeiculoEntrada, VeiculoResumo,
} from './modelos';

@Injectable({ providedIn: 'root' })
export class OficinaService {
  private readonly http = inject(HttpClient);

  // Clientes
  listarClientes() {
    return this.http.get<Cliente[]>(`${API_URL}/clientes`);
  }

  obterCliente(id: string) {
    return this.http.get<Cliente>(`${API_URL}/clientes/${id}`);
  }

  criarCliente(dados: ClienteEntrada) {
    return this.http.post<Cliente>(`${API_URL}/clientes`, dados);
  }

  atualizarCliente(id: string, dados: ClienteEntrada) {
    return this.http.put<void>(`${API_URL}/clientes/${id}`, dados);
  }

  excluirCliente(id: number) {
    return this.http.delete<void>(`${API_URL}/clientes/${id}`);
  }

  // Veículos
  listarTodosVeiculos() {
    return this.http.get<VeiculoResumo[]>(`${API_URL}/veiculos`);
  }

  listarVeiculos(clienteId: string) {
    return this.http.get<Veiculo[]>(`${API_URL}/clientes/${clienteId}/veiculos`);
  }

  criarVeiculo(dados: VeiculoEntrada) {
    return this.http.post<VeiculoResumo>(`${API_URL}/veiculos`, dados);
  }

  atualizarVeiculo(id: number, dados: VeiculoEntrada) {
    return this.http.put<void>(`${API_URL}/veiculos/${id}`, dados);
  }

  excluirVeiculo(id: number) {
    return this.http.delete<void>(`${API_URL}/veiculos/${id}`);
  }

  // Ordens de serviço
  listarOrdens() {
    return this.http.get<Ordem[]>(`${API_URL}/ordens`);
  }

  criarOrdem(dados: OrdemEntrada) {
    return this.http.post<Ordem>(`${API_URL}/ordens`, dados);
  }

  atualizarOrdem(id: number, dados: OrdemEntrada) {
    return this.http.put<void>(`${API_URL}/ordens/${id}`, dados);
  }

  excluirOrdem(id: number) {
    return this.http.delete<void>(`${API_URL}/ordens/${id}`);
  }

  // Relatório
  faturamento(inicio: string, fim: string) {
    let params = new HttpParams();
    if (inicio) params = params.set('inicio', inicio);
    if (fim) params = params.set('fim', fim);
    return this.http.get<RelatorioFaturamento>(`${API_URL}/relatorios/faturamento`, { params });
  }
}
