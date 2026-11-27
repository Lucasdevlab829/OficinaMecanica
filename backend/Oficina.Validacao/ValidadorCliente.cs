using System.Text.RegularExpressions;

namespace Oficina.Validacao;

public static class ValidadorCliente
{
    private static readonly Regex FormatoEmail = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public static ResultadoValidacao Validar(string? nome, string? cpf, string? telefone, string? email)
    {
        var erros = new List<string>();

        // Regra 1: nome entre 3 e 100 caracteres
        var tamanhoNome = nome?.Trim().Length ?? 0;
        if (tamanhoNome < 3 || tamanhoNome > 100)
            erros.Add("O nome deve ter entre 3 e 100 caracteres.");

        // Regra 2: CPF com dígitos verificadores corretos
        if (!CpfValido(cpf))
            erros.Add("O CPF informado é inválido.");

        // Regra 3: telefone com DDD (10 ou 11 dígitos)
        if (!TelefoneValido(telefone))
            erros.Add("O telefone deve ter DDD e conter 10 ou 11 dígitos.");

        // Regra 4: e-mail em formato válido
        var emailLimpo = email?.Trim() ?? "";
        if (emailLimpo.Length > 150 || !FormatoEmail.IsMatch(emailLimpo))
            erros.Add("O e-mail informado é inválido.");

        return new ResultadoValidacao(erros);
    }

    public static string SomenteDigitos(string? texto) =>
        new((texto ?? "").Where(char.IsAsciiDigit).ToArray());

    public static bool CpfValido(string? cpf)
    {
        if (cpf is null || cpf.Any(c => !char.IsAsciiDigit(c) && c is not ('.' or '-' or ' ')))
            return false;

        var digitos = SomenteDigitos(cpf);
        if (digitos.Length != 11 || digitos.Distinct().Count() == 1)
            return false;

        return CalcularDigito(digitos, 9) == digitos[9] - '0'
            && CalcularDigito(digitos, 10) == digitos[10] - '0';
    }

    private static int CalcularDigito(string digitos, int quantidade)
    {
        var soma = 0;
        for (var i = 0; i < quantidade; i++)
            soma += (digitos[i] - '0') * (quantidade + 1 - i);

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    private static bool TelefoneValido(string? telefone)
    {
        if (telefone is null || telefone.Any(c => !char.IsAsciiDigit(c) && c is not ('(' or ')' or '-' or ' ')))
            return false;

        return SomenteDigitos(telefone).Length is 10 or 11;
    }
}
