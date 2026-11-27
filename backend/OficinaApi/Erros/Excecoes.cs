namespace OficinaApi.Erros;

public record RespostaErro(IReadOnlyList<string> Erros);

/// <summary>Dado inválido ou regra de negócio violada (HTTP 400).</summary>
public class RegraException : Exception
{
    public RegraException(params string[] erros) : this((IReadOnlyList<string>)erros) { }

    public RegraException(IReadOnlyList<string> erros) : base(string.Join(" ", erros))
    {
        Erros = erros;
    }

    public IReadOnlyList<string> Erros { get; }
}

/// <summary>Registro inexistente (HTTP 404).</summary>
public class NaoEncontradoException : Exception
{
    public NaoEncontradoException(string mensagem) : base(mensagem) { }
}
