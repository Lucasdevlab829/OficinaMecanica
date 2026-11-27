using Microsoft.EntityFrameworkCore;
using Oficina.Validacao;
using OficinaApi.Dados;
using OficinaApi.Erros;
using OficinaApi.Modelos;

namespace OficinaApi.Services;

public interface IClienteService
{
    Task<List<ClienteDto>> ListarAsync();
    Task<ClienteDto> ObterAsync(int id);
    Task<List<VeiculoComOrdensDto>> ListarVeiculosAsync(int id);
    Task<ClienteDto> CriarAsync(ClienteEntradaDto dto);
    Task AtualizarAsync(int id, ClienteEntradaDto dto);
    Task ExcluirAsync(int id);
}

public class ClienteService : IClienteService
{
    private readonly OficinaDbContext _banco;

    public ClienteService(OficinaDbContext banco) => _banco = banco;

    public async Task<List<ClienteDto>> ListarAsync()
    {
        var clientes = await _banco.Clientes.AsNoTracking().OrderBy(c => c.Nome).ToListAsync();
        return clientes.Select(c => c.ParaDto()).ToList();
    }

    public async Task<ClienteDto> ObterAsync(int id) => (await BuscarAsync(id)).ParaDto();

    public async Task<List<VeiculoComOrdensDto>> ListarVeiculosAsync(int id)
    {
        await BuscarAsync(id);

        var veiculos = await _banco.Veiculos.AsNoTracking()
            .Include(v => v.Ordens)
            .Where(v => v.ClienteId == id)
            .OrderBy(v => v.Placa)
            .ToListAsync();

        return veiculos.Select(v => new VeiculoComOrdensDto(
            v.Id, v.Placa, v.Marca, v.Modelo, v.Ano,
            v.Ordens.OrderByDescending(o => o.DataAbertura).Select(o => o.ParaDto()).ToList()))
            .ToList();
    }

    public async Task<ClienteDto> CriarAsync(ClienteEntradaDto dto)
    {
        var cliente = new Cliente();
        await PreencherAsync(cliente, dto);
        _banco.Clientes.Add(cliente);
        await _banco.SaveChangesAsync();
        return cliente.ParaDto();
    }

    public async Task AtualizarAsync(int id, ClienteEntradaDto dto)
    {
        var cliente = await BuscarAsync(id);
        await PreencherAsync(cliente, dto);
        await _banco.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var cliente = await BuscarAsync(id);

        // Regra de negócio: não excluir cliente com veículos
        if (await _banco.Veiculos.AnyAsync(v => v.ClienteId == id))
            throw new RegraException("Não é possível excluir um cliente que possui veículos.");

        _banco.Clientes.Remove(cliente);
        await _banco.SaveChangesAsync();
    }

    private async Task<Cliente> BuscarAsync(int id) =>
        await _banco.Clientes.FindAsync(id)
        ?? throw new NaoEncontradoException($"Cliente {id} não encontrado.");

    private async Task PreencherAsync(Cliente cliente, ClienteEntradaDto dto)
    {
        var validacao = ValidadorCliente.Validar(dto.Nome, dto.Cpf, dto.Telefone, dto.Email);
        if (!validacao.Valido)
            throw new RegraException(validacao.Erros);

        // Regra de negócio: CPF único
        var cpf = ValidadorCliente.SomenteDigitos(dto.Cpf);
        if (await _banco.Clientes.AnyAsync(c => c.Cpf == cpf && c.Id != cliente.Id))
            throw new RegraException("Já existe um cliente com este CPF.");

        cliente.Nome = dto.Nome!.Trim();
        cliente.Cpf = cpf;
        cliente.Telefone = ValidadorCliente.SomenteDigitos(dto.Telefone);
        cliente.Email = dto.Email!.Trim();
    }
}
