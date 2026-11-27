using Microsoft.EntityFrameworkCore;
using Oficina.Validacao;
using OficinaApi.Dados;
using OficinaApi.Erros;
using OficinaApi.Modelos;

namespace OficinaApi.Services;

public interface IVeiculoService
{
    Task<List<VeiculoDto>> ListarAsync();
    Task<VeiculoDto> ObterAsync(int id);
    Task<VeiculoDto> CriarAsync(VeiculoEntradaDto dto);
    Task AtualizarAsync(int id, VeiculoEntradaDto dto);
    Task ExcluirAsync(int id);
}

public class VeiculoService : IVeiculoService
{
    private readonly OficinaDbContext _banco;

    public VeiculoService(OficinaDbContext banco) => _banco = banco;

    public async Task<List<VeiculoDto>> ListarAsync()
    {
        var veiculos = await _banco.Veiculos.AsNoTracking().OrderBy(v => v.Placa).ToListAsync();
        return veiculos.Select(v => v.ParaDto()).ToList();
    }

    public async Task<VeiculoDto> ObterAsync(int id) => (await BuscarAsync(id)).ParaDto();

    public async Task<VeiculoDto> CriarAsync(VeiculoEntradaDto dto)
    {
        var veiculo = new Veiculo();
        await PreencherAsync(veiculo, dto);
        _banco.Veiculos.Add(veiculo);
        await _banco.SaveChangesAsync();
        return veiculo.ParaDto();
    }

    public async Task AtualizarAsync(int id, VeiculoEntradaDto dto)
    {
        var veiculo = await BuscarAsync(id);
        await PreencherAsync(veiculo, dto);
        await _banco.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var veiculo = await BuscarAsync(id);

        if (await _banco.Ordens.AnyAsync(o => o.VeiculoId == id))
            throw new RegraException("Não é possível excluir um veículo que possui ordens de serviço.");

        _banco.Veiculos.Remove(veiculo);
        await _banco.SaveChangesAsync();
    }

    private async Task<Veiculo> BuscarAsync(int id) =>
        await _banco.Veiculos.FindAsync(id)
        ?? throw new NaoEncontradoException($"Veículo {id} não encontrado.");

    private async Task PreencherAsync(Veiculo veiculo, VeiculoEntradaDto dto)
    {
        var validacao = ValidadorVeiculo.Validar(dto.Placa, dto.Marca, dto.Modelo, dto.Ano, DateTime.Today.Year);
        if (!validacao.Valido)
            throw new RegraException(validacao.Erros);

        if (!await _banco.Clientes.AnyAsync(c => c.Id == dto.ClienteId))
            throw new NaoEncontradoException($"Cliente {dto.ClienteId} não encontrado.");

        // Regra de negócio: placa única
        var placa = ValidadorVeiculo.NormalizarPlaca(dto.Placa);
        if (await _banco.Veiculos.AnyAsync(v => v.Placa == placa && v.Id != veiculo.Id))
            throw new RegraException("Já existe um veículo com esta placa.");

        veiculo.Placa = placa;
        veiculo.Marca = dto.Marca!.Trim();
        veiculo.Modelo = dto.Modelo!.Trim();
        veiculo.Ano = dto.Ano;
        veiculo.ClienteId = dto.ClienteId;
    }
}
