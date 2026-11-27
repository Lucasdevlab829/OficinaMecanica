using Microsoft.EntityFrameworkCore;
using OficinaApi.Dados;
using OficinaApi.Erros;
using OficinaApi.Modelos;

namespace OficinaApi.Services;

public interface IRelatorioService
{
    Task<RelatorioFaturamentoDto> FaturamentoAsync(DateOnly? inicio, DateOnly? fim);
}

public class RelatorioService : IRelatorioService
{
    private readonly OficinaDbContext _banco;

    public RelatorioService(OficinaDbContext banco) => _banco = banco;

    public async Task<RelatorioFaturamentoDto> FaturamentoAsync(DateOnly? inicio, DateOnly? fim)
    {
        if (inicio > fim)
            throw new RegraException("A data inicial não pode ser maior que a data final.");

        var consulta = _banco.Ordens.AsNoTracking()
            .Include(o => o.Veiculo!).ThenInclude(v => v.Cliente)
            .Where(o => o.Status == StatusOrdem.Concluida);

        if (inicio is not null)
        {
            var de = inicio.Value.ToDateTime(TimeOnly.MinValue);
            consulta = consulta.Where(o => o.DataConclusao >= de);
        }

        if (fim is not null)
        {
            var ate = fim.Value.ToDateTime(TimeOnly.MaxValue);
            consulta = consulta.Where(o => o.DataConclusao <= ate);
        }

        // Os valores são somados em memória: o SQLite não soma o tipo decimal
        var ordens = await consulta.ToListAsync();

        var maoDeObra = ordens.Sum(o => o.ValorMaoDeObra);
        var pecas = ordens.Sum(o => o.ValorPecas);
        var total = maoDeObra + pecas;
        var ticketMedio = ordens.Count == 0 ? 0 : Math.Round(total / ordens.Count, 2);

        var porCliente = ordens
            .GroupBy(o => new { o.Veiculo!.ClienteId, o.Veiculo.Cliente!.Nome })
            .Select(g => new FaturamentoClienteDto(
                g.Key.Nome, g.Count(), g.Sum(o => o.ValorMaoDeObra + o.ValorPecas)))
            .OrderByDescending(f => f.Total)
            .ToList();

        return new RelatorioFaturamentoDto(ordens.Count, maoDeObra, pecas, total, ticketMedio, porCliente);
    }
}
