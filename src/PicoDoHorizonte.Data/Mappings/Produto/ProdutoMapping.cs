using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PicoDoHorizonte.Business.Produto.Models;

namespace PicoDoHorizonte.Data.Mappings;

public class ProdutoMapping : IEntityTypeConfiguration<ProdutoModel>
{
    public void Configure(EntityTypeBuilder<ProdutoModel> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nome)
            .IsRequired()
            .HasColumnType("varchar(200)");

        builder.Property(p => p.Descricao)
            .IsRequired()
            .HasColumnType("varchar(1000)");

        builder.Property(p => p.Volume)
            .IsRequired()
            .HasColumnType("varchar(20)");

        builder.Property(p => p.TeorAlcoolico)
            .IsRequired()
            .HasColumnType("decimal(5,2)");

        builder.Property(p => p.Slug)
            .IsRequired()
            .HasColumnType("varchar(200)");

        builder.HasIndex(p => p.Slug)
            .IsUnique()
            .HasDatabaseName("IX_Produtos_Slug");

        builder.HasMany(p => p.Imagens)
            .WithOne(i => i.Produto)
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("Produtos");
    }
}