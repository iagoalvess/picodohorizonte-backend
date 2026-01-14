using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PicoDoHorizonte.Business.Produto.Models;

namespace PicoDoHorizonte.Data.Mappings;

public class ProdutoAnalyticsMapping : IEntityTypeConfiguration<ProdutoAnalyticsModel>
{
    public void Configure(EntityTypeBuilder<ProdutoAnalyticsModel> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.TipoEvento)
            .IsRequired();
        builder.Property(p => p.DataEvento)
            .IsRequired();
        builder.HasOne(p => p.Produto)
            .WithMany(p => p.Analytics)
            .HasForeignKey(p => p.ProdutoId);
        builder.ToTable("ProdutoAnalytics");
    }
}
