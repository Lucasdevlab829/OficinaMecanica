namespace Oficina.Validacao.Testes;

public class ValidadorOrdemServicoTestes
{
    [Fact]
    public void Validar_OrdemCorreta_DeveSerValida()
    {
        // Arrange
        var descricao = "Troca de óleo e filtro";

        // Act
        var resultado = ValidadorOrdemServico.Validar(descricao, 80m, 150m);

        // Assert
        Assert.True(resultado.Valido);
    }

    [Fact]
    public void Validar_ValorNegativo_DeveRetornarErro()
    {
        // Arrange
        var maoDeObra = -1m;

        // Act
        var resultado = ValidadorOrdemServico.Validar("Troca de óleo", maoDeObra, 150m);

        // Assert
        Assert.False(resultado.Valido);
    }

    [Fact]
    public void Validar_SemValores_DeveRetornarErro()
    {
        // Arrange
        var valor = 0m;

        // Act
        var resultado = ValidadorOrdemServico.Validar("Troca de óleo", valor, valor);

        // Assert
        Assert.Contains("Informe um valor de mão de obra ou de peças.", resultado.Erros);
    }
}
