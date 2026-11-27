using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaApi.Modelos;
using OficinaApi.Services;

namespace OficinaApi.Controllers;

[ApiController]
[Authorize]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _servico;

    public ClientesController(IClienteService servico) => _servico = servico;

    [HttpGet]
    public async Task<ActionResult<List<ClienteDto>>> Listar() => Ok(await _servico.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteDto>> Obter(int id) => Ok(await _servico.ObterAsync(id));

    [HttpGet("{id:int}/veiculos")]
    public async Task<ActionResult<List<VeiculoComOrdensDto>>> ListarVeiculos(int id) =>
        Ok(await _servico.ListarVeiculosAsync(id));

    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Criar(ClienteEntradaDto dto)
    {
        var criado = await _servico.CriarAsync(dto);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado); // 201 + Location
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, ClienteEntradaDto dto)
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
