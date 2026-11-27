using Microsoft.EntityFrameworkCore;

namespace OficinaApi.Erros;

/// <summary>Middleware que converte exceções em respostas HTTP.</summary>
public class TratamentoErros
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<TratamentoErros> _log;

    public TratamentoErros(RequestDelegate proximo, ILogger<TratamentoErros> log)
    {
        _proximo = proximo;
        _log = log;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _proximo(contexto);
        }
        catch (RegraException ex)
        {
            await Responder(contexto, StatusCodes.Status400BadRequest, ex.Erros);
        }
        catch (NaoEncontradoException ex)
        {
            await Responder(contexto, StatusCodes.Status404NotFound, new[] { ex.Message });
        }
        catch (DbUpdateException ex)
        {
            _log.LogWarning(ex, "Falha ao gravar no banco");
            await Responder(contexto, StatusCodes.Status400BadRequest,
                new[] { "Não foi possível gravar: verifique se há dados duplicados ou vinculados." });
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Erro inesperado");
            await Responder(contexto, StatusCodes.Status500InternalServerError,
                new[] { "Erro interno no servidor." });
        }
    }

    private static Task Responder(HttpContext contexto, int status, IReadOnlyList<string> erros)
    {
        contexto.Response.StatusCode = status;
        return contexto.Response.WriteAsJsonAsync(new RespostaErro(erros));
    }
}
