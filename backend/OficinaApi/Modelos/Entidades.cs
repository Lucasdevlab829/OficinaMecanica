namespace OficinaApi.Modelos;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Cpf { get; set; } = "";
    public string Telefone { get; set; } = "";
    public string Email { get; set; } = "";
    public List<Veiculo> Veiculos { get; set; } = new();
}

public class Veiculo
{
    public int Id { get; set; }
    public string Placa { get; set; } = "";
    public string Marca { get; set; } = "";
    public string Modelo { get; set; } = "";
    public int Ano { get; set; }
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public List<OrdemServico> Ordens { get; set; } = new();
}

public enum StatusOrdem
{
    Aberta,
    EmAndamento,
    Concluida,
    Cancelada
}

public class OrdemServico
{
    public int Id { get; set; }
    public string Descricao { get; set; } = "";
    public decimal ValorMaoDeObra { get; set; }
    public decimal ValorPecas { get; set; }
    public StatusOrdem Status { get; set; }
    public DateTime DataAbertura { get; set; }
    public DateTime? DataConclusao { get; set; }
    public int VeiculoId { get; set; }
    public Veiculo? Veiculo { get; set; }
}

public class Usuario
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string SenhaHash { get; set; } = "";
}
