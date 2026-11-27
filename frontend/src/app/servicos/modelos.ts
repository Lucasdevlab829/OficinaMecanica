export interface Cliente {
  id: number;
  nome: string;
  cpf: string;
  telefone: string;
  email: string;
}

export type ClienteEntrada = Omit<Cliente, 'id'>;

export type StatusOrdem = 'Aberta' | 'EmAndamento' | 'Concluida' | 'Cancelada';

export const NOMES_STATUS: Record<StatusOrdem, string> = {
  Aberta: 'Aberta',
  EmAndamento: 'Em andamento',
  Concluida: 'Concluída',
  Cancelada: 'Cancelada',
};

export interface OrdemEntrada {
  descricao: string;
  valorMaoDeObra: number;
  valorPecas: number;
  status: StatusOrdem;
  veiculoId: number;
}

export interface Ordem extends OrdemEntrada {
  id: number;
  valorTotal: number;
  dataAbertura: string;
  dataConclusao: string | null;
}

export interface VeiculoBase {
  id: number;
  placa: string;
  marca: string;
  modelo: string;
  ano: number;
}

/** Veículo devolvido por /clientes/{id}/veiculos. */
export interface Veiculo extends VeiculoBase {
  ordens: Ordem[];
}

/** Veículo devolvido por /veiculos. */
export interface VeiculoResumo extends VeiculoBase {
  clienteId: number;
}

export type VeiculoEntrada = Omit<VeiculoResumo, 'id'>;

export interface RelatorioFaturamento {
  quantidadeOrdens: number;
  totalMaoDeObra: number;
  totalPecas: number;
  faturamento: number;
  ticketMedio: number;
  porCliente: { cliente: string; quantidade: number; total: number }[];
}
