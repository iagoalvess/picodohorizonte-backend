using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PicoDoHorizonte.Business.Usuario.Models;

namespace PicoDoHorizonte.Data.Mappings;

public class UsuarioMapping : IEntityTypeConfiguration<UsuarioModel>
{
    public void Configure(EntityTypeBuilder<UsuarioModel> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nome)
            .IsRequired()
            .HasColumnType("varchar(200)");

        builder.Property(u => u.Email)
            .IsRequired()
            .HasColumnType("varchar(100)");

        builder.Property(u => u.SenhaHash)
            .IsRequired()
            .HasColumnType("varchar(255)");

        builder.Property(u => u.Telefone)
            .HasColumnType("varchar(20)");

        builder.Property(u => u.MfaCodigo)
            .HasColumnType("varchar(6)")
            .IsRequired(false);

        builder.Property(u => u.MfaExpiracao)
            .IsRequired(false);

        builder.ToTable("Usuarios");
    }
}