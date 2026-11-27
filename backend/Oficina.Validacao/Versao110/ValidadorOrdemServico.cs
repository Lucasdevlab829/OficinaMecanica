namespace Oficina.Validacao;

/// <summary>Adicionado na versão 1.1.0 (mudança compatível: SemVer MINOR).</summary>
public static class ValidadorOrdemServico
{
    public const decimal ValorMaximo = 1_000_000m;

    public static ResultadoValidacao Validar(string? descricao, decimal valorMaoDeObra, decimal valorPecas)
    {
        var erros = new List<string>();

        // Regra 8: descrição entre 5 e 500 caracteres
        var tamanho = descricao?.Trim().Length ?? 0;
        if (tamanho < 5 || tamanho > 500)
            erros.Add("A descrição deve ter entre 5 e 500 caracteres.");

        // Regra 9: valores não negativos e com limite máximo
        if (valorMaoDeObra < 0 || valorMaoDeObra > ValorMaximo)
            erros.Add("O valor da mão de obra deve estar entre 0 e 1.000.000.");

        if (valorPecas < 0 || valorPecas > ValorMaximo)
            erros.Add("O valor das peças deve estar entre 0 e 1.000.000.");

        // Regra 10: a ordem precisa ter algum valor
        if (valorMaoDeObra == 0 && valorPecas == 0)
            erros.Add("Informe um valor de mão de obra ou de peças.");

        return new ResultadoValidacao(erros);
    }
}
