namespace Oficina.Validacao;

/// <summary>Resultado de uma validação, com todas as mensagens de erro.</summary>
public class ResultadoValidacao
{
    public ResultadoValidacao(IEnumerable<string> erros)
    {
        Erros = erros.ToList();
    }

    public IReadOnlyList<string> Erros { get; }

    public bool Valido => Erros.Count == 0;
}
