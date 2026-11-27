namespace OficinaApi.Modelos;

public static class Mapeamentos
{
    public static ClienteDto ParaDto(this Cliente c) =>
        new(c.Id, c.Nome, c.Cpf, c.Telefone, c.Email);

    public static VeiculoDto ParaDto(this Veiculo v) =>
        new(v.Id, v.Placa, v.Marca, v.Modelo, v.Ano, v.ClienteId);

    public static OrdemDto ParaDto(this OrdemServico o) =>
        new(o.Id, o.Descricao, o.ValorMaoDeObra, o.ValorPecas, o.ValorMaoDeObra + o.ValorPecas,
            o.Status, o.DataAbertura, o.DataConclusao, o.VeiculoId);
}
