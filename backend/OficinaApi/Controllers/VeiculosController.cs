using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaApi.Modelos;
using OficinaApi.Services;

namespace OficinaApi.Controllers;

[ApiController]
[Authorize]
[Route("api/veiculos")]
public class VeiculosController : ControllerBase
{
    private readonly IVeiculoService _servico;

    public VeiculosController(IVeiculoService servico) => _servico = servico;

    [HttpGet]
    public async Task<ActionResult<List<VeiculoDto>>> Listar() => Ok(await _servico.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VeiculoDto>> Obter(int id) => Ok(await _servico.ObterAsync(id));

    [HttpPost]
    public async Task<ActionResult<VeiculoDto>> Criar(VeiculoEntradaDto dto)
    {
        var criado = await _servico.CriarAsync(dto);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado); // 201 + Location
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, VeiculoEntradaDto dto)
    {
        await _servico.AtualizarAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _servico.ExcluirAsync(id);
        return NoContent();
    }
}
