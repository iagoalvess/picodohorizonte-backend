using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PicoDoHorizonte.Business.AuditLog.Models;

namespace PicoDoHorizonte.Data.Mappings.AuditLog;

/// <summary>
/// Configuração do mapeamento da entidade AuditLog para o banco de dados.
/// </summary>
public class AuditLogMapping : IEntityTypeConfiguration<AuditLogModel>
{
    /// <summary>
    /// Configura as colunas, chaves e restrições da tabela de auditoria.
    /// </summary>
    public void Configure(EntityTypeBuilder<AuditLogModel> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.UsuarioId)
            .IsRequired();

        builder.Property(a => a.Entidade)
            .IsRequired()
            .HasColumnType("varchar(100)");

        builder.Property(a => a.EntidadeId)
            .IsRequired();

        builder.Property(a => a.TipoAcao)
            .IsRequired()
            .HasColumnType("varchar(50)");

        builder.Property(a => a.ValoresAntigos)
            .HasColumnType("jsonb");

        builder.Property(a => a.ValoresNovos)
            .HasColumnType("jsonb");

        builder.Property(a => a.DataExecucao)
            .IsRequired();

        builder.HasIndex(a => a.UsuarioId)
            .HasDatabaseName("IX_AuditLogs_UsuarioId");

        builder.HasIndex(a => new { a.Entidade, a.EntidadeId })
            .HasDatabaseName("IX_AuditLogs_Entidade_EntidadeId");

        builder.HasIndex(a => a.DataExecucao)
            .HasDatabaseName("IX_AuditLogs_DataExecucao");

        builder.ToTable("AuditLogs");
    }
}
