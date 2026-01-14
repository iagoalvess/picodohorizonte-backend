using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PicoDoHorizonte.Business.Produto.Models;

namespace PicoDoHorizonte.Data.Mappings;

public class ImagemProdutoMapping : IEntityTypeConfiguration<ImagemProdutoModel>
{
    public void Configure(EntityTypeBuilder<ImagemProdutoModel> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.NomeArquivo)
            .IsRequired()
            .HasColumnType("varchar(255)");

        builder.Property(i => i.Ordem)
            .IsRequired();

        builder.HasOne(i => i.Produto)
            .WithMany(p => p.Imagens)
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("ImagensProdutos");
    }
}
