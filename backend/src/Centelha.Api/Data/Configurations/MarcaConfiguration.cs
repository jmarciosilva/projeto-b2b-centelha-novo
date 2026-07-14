using Centelha.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Centelha.Api.Data.Configurations;

// Configuracao da tabela de marcas no SQL Server.
public sealed class MarcaConfiguration : IEntityTypeConfiguration<Marca>
{
    public void Configure(EntityTypeBuilder<Marca> builder)
    {
        builder.ToTable("Marcas");

        builder.HasKey(marca => marca.Id);

        builder.Property(marca => marca.Nome)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(marca => marca.CodigoErp)
            .HasMaxLength(40)
            .IsRequired();

        builder.HasIndex(marca => marca.CodigoErp)
            .IsUnique();

        builder.Property(marca => marca.Chave)
            .HasMaxLength(80)
            .IsRequired();

        builder.HasIndex(marca => marca.Chave)
            .IsUnique();

        builder.Property(marca => marca.MarkupPadraoColecao)
            .HasColumnType("decimal(18,4)");

        builder.Property(marca => marca.MarkupPadraoEstoque)
            .HasColumnType("decimal(18,4)");

        builder.Property(marca => marca.ValorMinimoPedido)
            .HasColumnType("decimal(18,2)");

        builder.Property(marca => marca.ParcelaMinima)
            .HasColumnType("decimal(18,2)");

        builder.Property(marca => marca.CriadoEmUtc)
            .IsRequired();
    }
}
