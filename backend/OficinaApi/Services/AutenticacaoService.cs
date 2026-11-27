using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OficinaApi.Dados;
using OficinaApi.Modelos;

namespace OficinaApi.Services;

public interface IAutenticacaoService
{
    /// <summary>Retorna null quando login ou senha estão incorretos.</summary>
    Task<TokenDto?> EntrarAsync(LoginDto dto);
}

public class AutenticacaoService : IAutenticacaoService
{
    private readonly OficinaDbContext _banco;
    private readonly IConfiguration _configuracao;

    public AutenticacaoService(OficinaDbContext banco, IConfiguration configuracao)
    {
        _banco = banco;
        _configuracao = configuracao;
    }

    public async Task<TokenDto?> EntrarAsync(LoginDto dto)
    {
        var usuario = await _banco.Usuarios.FirstOrDefaultAsync(u => u.Login == dto.Login);
        if (usuario is null || string.IsNullOrEmpty(dto.Senha))
            return null;

        var verificacao = new PasswordHasher<Usuario>()
            .VerifyHashedPassword(usuario, usuario.SenhaHash, dto.Senha);
        if (verificacao == PasswordVerificationResult.Failed)
            return null;

        return GerarToken(usuario);
    }

    private TokenDto GerarToken(Usuario usuario)
    {
        var expiraEm = DateTime.UtcNow.AddMinutes(_configuracao.GetValue<int>("Jwt:ExpiracaoMinutos"));
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuracao["Jwt:Chave"]!));

        var token = new JwtSecurityToken(
            issuer: _configuracao["Jwt:Emissor"],
            audience: _configuracao["Jwt:Publico"],
            claims: new[] { new Claim(ClaimTypes.Name, usuario.Login) },
            expires: expiraEm,
            signingCredentials: new SigningCredentials(chave, SecurityAlgorithms.HmacSha256));

        return new TokenDto(new JwtSecurityTokenHandler().WriteToken(token), expiraEm);
    }
}
