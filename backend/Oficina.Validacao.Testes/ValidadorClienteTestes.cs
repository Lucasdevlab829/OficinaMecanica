namespace Oficina.Validacao.Testes;

public class ValidadorClienteTestes
{
    [Fact]
    public void Validar_ClienteCorreto_DeveSerValido()
    {
        // Arrange
        var nome = "Maria Souza";
        var cpf = "529.982.247-25";
        var telefone = "(11) 98765-4321";
        var email = "maria@email.com";

        // Act
        var resultado = ValidadorCliente.Validar(nome, cpf, telefone, email);

        // Assert
        Assert.True(resultado.Valido);
        Assert.Empty(resultado.Erros);
    }

    [Theory]
    [InlineData("529.982.247-25", true)]
    [InlineData("11144477735", true)]
    [InlineData("529.982.247-24", false)]
    [InlineData("111.111.111-11", false)]
    [InlineData("123", false)]
    [InlineData("abc52998224725", false)]
    [InlineData(null, false)]
    public void CpfValido_DeveRetornarEsperado(string? cpf, bool esperado)
    {
        // Arrange: dados recebidos por parâmetro

        // Act
        var resultado = ValidadorCliente.CpfValido(cpf);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void Validar_NomeCurto_DeveRetornarErro()
    {
        // Arrange
        var nome = "Al";

        // Act
        var resultado = ValidadorCliente.Validar(nome, "52998224725", "11987654321", "al@email.com");

        // Assert
        Assert.False(resultado.Valido);
        Assert.Contains("O nome deve ter entre 3 e 100 caracteres.", resultado.Erros);
    }

    [Fact]
    public void Validar_TelefoneSemDdd_DeveRetornarErro()
    {
        // Arrange
        var telefone = "98765-4321";

        // Act
        var resultado = ValidadorCliente.Validar("Maria Souza", "52998224725", telefone, "m@email.com");

        // Assert
        Assert.Single(resultado.Erros);
    }

    [Fact]
    public void Validar_EmailSemArroba_DeveRetornarErro()
    {
        // Arrange
        var email = "maria.email.com";

        // Act
        var resultado = ValidadorCliente.Validar("Maria Souza", "52998224725", "11987654321", email);

        // Assert
        Assert.Contains("O e-mail informado é inválido.", resultado.Erros);
    }

    [Fact]
    public void Validar_TudoNulo_DeveRetornarQuatroErros()
    {
        // Arrange
        string? vazio = null;

        // Act
        var resultado = ValidadorCliente.Validar(vazio, vazio, vazio, vazio);

        // Assert
        Assert.Equal(4, resultado.Erros.Count);
    }
}
