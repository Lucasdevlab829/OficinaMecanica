using Microsoft.EntityFrameworkCore;
using OficinaApi.Modelos;

namespace OficinaApi.Dados;

public class OficinaDbContext : DbContext
{
    public OficinaDbContext(DbContextOptions<OficinaDbContext> opcoes) : base(opcoes) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<OrdemServico> Ordens => Set<OrdemServico>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        // Relacionamentos 1:N sem exclusão em cascata
        modelo.Entity<Veiculo>()
            .HasOne(v => v.Cliente)
            .WithMany(c => c.Veiculos)
            .HasForeignKey(v => v.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelo.Entity<OrdemServico>()
            .HasOne(o => o.Veiculo)
            .WithMany(v => v.Ordens)
            .HasForeignKey(o => o.VeiculoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Evolução do modelo (segunda migration): índices únicos
        modelo.Entity<Cliente>().HasIndex(c => c.Cpf).IsUnique(); // migration-2
        modelo.Entity<Veiculo>().HasIndex(v => v.Placa).IsUnique(); // migration-2
        modelo.Entity<Usuario>().HasIndex(u => u.Login).IsUnique(); // migration-2
    }
}
