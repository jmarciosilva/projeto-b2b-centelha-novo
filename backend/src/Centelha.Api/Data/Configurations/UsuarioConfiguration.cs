using Centelha.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Centelha.Api.Data.Configurations;

// Configuracao da tabela de usuarios no SQL Server.
public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(usuario => usuario.Id);

        builder.Property(usuario => usuario.Login)
            .HasMaxLength(80)
            .IsRequired();

        builder.HasIndex(usuario => usuario.Login)
            .IsUnique();

        builder.Property(usuario => usuario.Nome)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(usuario => usuario.Email)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasIndex(usuario => usuario.Email)
            .IsUnique();

        builder.Property(usuario => usuario.TelefoneCelular)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(usuario => usuario.TipoUsuario)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(usuario => usuario.Situacao)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(usuario => usuario.CriadoEmUtc)
            .IsRequired();
    }
}
