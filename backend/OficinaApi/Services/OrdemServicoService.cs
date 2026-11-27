using Microsoft.EntityFrameworkCore;
using Oficina.Validacao;
using OficinaApi.Dados;
using OficinaApi.Erros;
using OficinaApi.Modelos;

namespace OficinaApi.Services;

public interface IOrdemServicoService
{
    Task<List<OrdemDto>> ListarAsync();
    Task<OrdemDto> ObterAsync(int id);
    Task<OrdemDto> CriarAsync(OrdemEntradaDto dto);
    Task AtualizarAsync(int id, OrdemEntradaDto dto);
    Task ExcluirAsync(int id);
}

public class OrdemServicoService : IOrdemServicoService
{
    private readonly OficinaDbContext _banco;

    public OrdemServicoService(OficinaDbContext banco) => _banco = banco;

    public async Task<List<OrdemDto>> ListarAsync()
    {
        var ordens = await _banco.Ordens.AsNoTracking().OrderByDescending(o => o.DataAbertura).ToListAsync();
        return ordens.Select(o => o.ParaDto()).ToList();
    }

    public async Task<OrdemDto> ObterAsync(int id) => (await BuscarAsync(id)).ParaDto();

    public async Task<OrdemDto> CriarAsync(OrdemEntradaDto dto)
    {
        var ordem = new OrdemServico { DataAbertura = DateTime.Now };
        await PreencherAsync(ordem, dto);
        _banco.Ordens.Add(ordem);
        await _banco.SaveChangesAsync();
        return ordem.ParaDto();
    }

    public async Task AtualizarAsync(int id, OrdemEntradaDto dto)
    {
        var ordem = await BuscarAsync(id);

        // Regra de negócio: ordem concluída não pode mais ser alterada
        if (ordem.Status == StatusOrdem.Concluida)
            throw new RegraException("Uma ordem concluída não pode ser alterada.");

        await PreencherAsync(ordem, dto);
        await _banco.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var ordem = await BuscarAsync(id);

        if (ordem.Status == StatusOrdem.Concluida)
            throw new RegraException("Uma ordem concluída não pode ser excluída.");

        _banco.Ordens.Remove(ordem);
        await _banco.SaveChangesAsync();
    }

    private async Task<OrdemServico> BuscarAsync(int id) =>
        await _banco.Ordens.FindAsync(id)
        ?? throw new NaoEncontradoException($"Ordem de serviço {id} não encontrada.");

    private async Task PreencherAsync(OrdemServico ordem, OrdemEntradaDto dto)
    {
        var validacao = ValidadorOrdemServico.Validar(dto.Descricao, dto.ValorMaoDeObra, dto.ValorPecas);
        if (!validacao.Valido)
            throw new RegraException(validacao.Erros);

        if (!await _banco.Veiculos.AnyAsync(v => v.Id == dto.VeiculoId))
            throw new NaoEncontradoException($"Veículo {dto.VeiculoId} não encontrado.");

        ordem.Descricao = dto.Descricao!.Trim();
        ordem.ValorMaoDeObra = dto.ValorMaoDeObra;
        ordem.ValorPecas = dto.ValorPecas;
        ordem.Status = dto.Status;
        ordem.VeiculoId = dto.VeiculoId;
        ordem.DataConclusao = dto.Status == StatusOrdem.Concluida ? DateTime.Now : null;
    }
}
