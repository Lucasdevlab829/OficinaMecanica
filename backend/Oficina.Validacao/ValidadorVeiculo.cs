using System.Text.RegularExpressions;

namespace Oficina.Validacao;

public static class ValidadorVeiculo
{
    public const int AnoMinimo = 1950;

    // Aceita o padrão antigo (ABC1234) e o Mercosul (ABC1D23)
    private static readonly Regex FormatoPlaca = new("^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$");

    public static ResultadoValidacao Validar(string? placa, string? marca, string? modelo, int ano, int anoAtual)
    {
        var erros = new List<string>();

        // Regra 5: placa no formato brasileiro
        if (!FormatoPlaca.IsMatch(NormalizarPlaca(placa)))
            erros.Add("A placa deve estar no formato ABC1234 ou ABC1D23.");

        // Regra 6: marca e modelo obrigatórios
        if (string.IsNullOrWhiteSpace(marca) || marca.Trim().Length > 50)
            erros.Add("A marca é obrigatória e deve ter no máximo 50 caracteres.");

        if (string.IsNullOrWhiteSpace(modelo) || modelo.Trim().Length > 50)
            erros.Add("O modelo é obrigatório e deve ter no máximo 50 caracteres.");

        // Regra 7: ano entre 1950 e o ano seguinte ao atual
        if (ano < AnoMinimo || ano > anoAtual + 1)
            erros.Add($"O ano deve estar entre {AnoMinimo} e {anoAtual + 1}.");

        return new ResultadoValidacao(erros);
    }

    public static string NormalizarPlaca(string? placa) =>
        (placa ?? "").Trim().Replace("-", "").ToUpperInvariant();
}
