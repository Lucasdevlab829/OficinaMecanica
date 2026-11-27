namespace OficinaApi.Modelos;

// Entrada: textos anuláveis para que as mensagens venham da biblioteca de validação
public record LoginDto(string? Login, string? Senha);
public record ClienteEntradaDto(string? Nome, string? Cpf, string? Telefone, string? Email);
public record VeiculoEntradaDto(string? Placa, string? Marca, string? Modelo, int Ano, int ClienteId);
public record OrdemEntradaDto(
    string? Descricao, decimal ValorMaoDeObra, decimal ValorPecas, StatusOrdem Status, int VeiculoId);

// Saída
public record TokenDto(string Token, DateTime ExpiraEm);
public record ClienteDto(int Id, string Nome, string Cpf, string Telefone, string Email);
public record VeiculoDto(int Id, string Placa, string Marca, string Modelo, int Ano, int ClienteId);
public record OrdemDto(
    int Id, string Descricao, decimal ValorMaoDeObra, decimal ValorPecas, decimal ValorTotal,
    StatusOrdem Status, DateTime DataAbertura, DateTime? DataConclusao, int VeiculoId);
public record VeiculoComOrdensDto(
    int Id, string Placa, string Marca, string Modelo, int Ano, IReadOnlyList<OrdemDto> Ordens);
public record FaturamentoClienteDto(string Cliente, int Quantidade, decimal Total);
public record RelatorioFaturamentoDto(
    int QuantidadeOrdens, decimal TotalMaoDeObra, decimal TotalPecas, decimal Faturamento,
    decimal TicketMedio, IReadOnlyList<FaturamentoClienteDto> PorCliente);
