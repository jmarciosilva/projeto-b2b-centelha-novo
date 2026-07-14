using Centelha.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Centelha.Api.Data;

// Contexto principal de dados do sistema Centelha.
public sealed class CentelhaDbContext : DbContext
{
    public CentelhaDbContext(DbContextOptions<CentelhaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Marca> Marcas => Set<Marca>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Mantem o mapeamento das tabelas centralizado e previsivel para evolucao do banco.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CentelhaDbContext).Assembly);
    }
}
