using Microsoft.AspNetCore.Mvc;
using OficinaApi.Erros;
using OficinaApi.Modelos;
using OficinaApi.Services;

namespace OficinaApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AutenticacaoController : ControllerBase
{
    private readonly IAutenticacaoService _servico;

    public AutenticacaoController(IAutenticacaoService servico) => _servico = servico;

    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login(LoginDto dto)
    {
        var token = await _servico.EntrarAsync(dto);
        if (token is null)
            return Unauthorized(new RespostaErro(new[] { "Usuário ou senha inválidos." }));

        return Ok(token);
    }
}
