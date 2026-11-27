namespace Oficina.Validacao.Testes;

public class ValidadorVeiculoTestes
{
    [Theory]
    [InlineData("ABC1234")]
    [InlineData("ABC-1234")]
    [InlineData("abc1d23")]
    public void Validar_PlacaCorreta_DeveSerValido(string placa)
    {
        // Arrange
        var anoAtual = 2026;

        // Act
        var resultado = ValidadorVeiculo.Validar(placa, "Fiat", "Uno", 2010, anoAtual);

        // Assert
        Assert.True(resultado.Valido);
    }

    [Fact]
    public void Validar_PlacaIncorreta_DeveRetornarErro()
    {
        // Arrange
        var placa = "12ABC34";

        // Act
        var resultado = ValidadorVeiculo.Validar(placa, "Fiat", "Uno", 2010, 2026);

        // Assert
        Assert.False(resultado.Valido);
    }

    [Theory]
    [InlineData(1949, false)]
    [InlineData(1950, true)]
    [InlineData(2027, true)]
    [InlineData(2028, false)]
    public void Validar_Ano_DeveRespeitarLimites(int ano, bool esperado)
    {
        // Arrange
        var anoAtual = 2026;

        // Act
        var resultado = ValidadorVeiculo.Validar("ABC1234", "Fiat", "Uno", ano, anoAtual);

        // Assert
        Assert.Equal(esperado, resultado.Valido);
    }

    [Fact]
    public void Validar_SemMarcaEModelo_DeveRetornarDoisErros()
    {
        // Arrange
        var marca = "";
        var modelo = "   ";

        // Act
        var resultado = ValidadorVeiculo.Validar("ABC1234", marca, modelo, 2010, 2026);

        // Assert
        Assert.Equal(2, resultado.Erros.Count);
    }
}
