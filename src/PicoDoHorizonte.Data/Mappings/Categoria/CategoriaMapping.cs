using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PicoDoHorizonte.Business.Categoria.Models;

namespace PicoDoHorizonte.Data.Categoria.Mappings;

/// <summary>
/// Configuração do mapeamento da entidade Categoria para o banco de dados.
/// </summary>
public class CategoriaMapping : IEntityTypeConfiguration<CategoriaModel>
{
    /// <summary>
    /// Configura as colunas, chaves e restrições da tabela.
    /// </summary>
    public void Configure(EntityTypeBuilder<CategoriaModel> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nome)
            .IsRequired()
            .HasColumnType("varchar(100)");

        builder.Property(c => c.Descricao)
            .IsRequired()
            .HasColumnType("varchar(500)");

        builder.ToTable("Categorias");
    }
}