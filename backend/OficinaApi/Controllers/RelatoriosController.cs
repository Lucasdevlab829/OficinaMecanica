using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaApi.Modelos;
using OficinaApi.Services;

namespace OficinaApi.Controllers;

[ApiController]
[Authorize]
[Route("api/relatorios")]
public class RelatoriosController : ControllerBase
{
    private readonly IRelatorioService _servico;

    public RelatoriosController(IRelatorioService servico) => _servico = servico;

    [HttpGet("faturamento")]
    public async Task<ActionResult<RelatorioFaturamentoDto>> Faturamento(
        [FromQuery] DateOnly? inicio, [FromQuery] DateOnly? fim) =>
        Ok(await _servico.FaturamentoAsync(inicio, fim));
}
