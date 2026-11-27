using Microsoft.AspNetCore.Identity;
using OficinaApi.Modelos;

namespace OficinaApi.Dados;

public static class SementeDados
{
    public static void Carregar(OficinaDbContext banco)
    {
        if (!banco.Usuarios.Any())
        {
            var admin = new Usuario { Login = "admin" };
            admin.SenhaHash = new PasswordHasher<Usuario>().HashPassword(admin, "Admin@123");
            banco.Usuarios.Add(admin);
        }

        if (!banco.Clientes.Any())
        {
            banco.Clientes.AddRange(
                new Cliente
                {
                    Nome = "Maria Souza", Cpf = "52998224725",
                    Telefone = "11987654321", Email = "maria@email.com",
                    Veiculos =
                    {
                        new Veiculo
                        {
                            Placa = "ABC1D23", Marca = "Fiat", Modelo = "Argo", Ano = 2021,
                            Ordens =
                            {
                                Concluida("Troca de óleo e filtros", 80m, 220m, new DateTime(2026, 10, 5)),
                                Concluida("Alinhamento e balanceamento", 150m, 0m, new DateTime(2026, 11, 3))
                            }
                        }
                    }
                },
                new Cliente
                {
                    Nome = "João Pereira", Cpf = "11144477735",
                    Telefone = "11912345678", Email = "joao@email.com",
                    Veiculos =
                    {
                        new Veiculo
                        {
                            Placa = "KLM4567", Marca = "Volkswagen", Modelo = "Gol", Ano = 2015,
                            Ordens =
                            {
                                Concluida("Troca das pastilhas de freio", 120m, 180m, new DateTime(2026, 11, 10)),
                                new OrdemServico
                                {
                                    Descricao = "Revisão da suspensão", ValorMaoDeObra = 300m,
                                    ValorPecas = 450m, Status = StatusOrdem.Aberta,
                                    DataAbertura = new DateTime(2026, 11, 20)
                                }
                            }
                        }
                    }
                });
        }

        banco.SaveChanges();
    }

    private static OrdemServico Concluida(string descricao, decimal maoDeObra, decimal pecas, DateTime data) =>
        new()
        {
            Descricao = descricao, ValorMaoDeObra = maoDeObra, ValorPecas = pecas,
            Status = StatusOrdem.Concluida, DataAbertura = data, DataConclusao = data.AddHours(17)
        };
}
