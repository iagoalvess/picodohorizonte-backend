using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Configuration;
using PicoDoHorizonte.Business.AuditLog.Models;
using PicoDoHorizonte.Business.Categoria.Models;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Models;
using PicoDoHorizonte.Business.Produto.Models;
using PicoDoHorizonte.Business.Usuario.Models;
using System.Text.Json;

namespace PicoDoHorizonte.Data.Context;

/// <summary>
/// Contexto principal de acesso a dados da aplicação, gerenciando as conexões com o PostgreSQL.
/// </summary>
public class PicoDoHorizonteDbContext : DbContext
{
    private readonly IUser? _user;
    private readonly bool _auditLogHabilitado;

    /// <summary>
    /// Inicializa uma nova instância do contexto com as opções fornecidas.
    /// Desabilita o rastreamento automático de mudanças para otimização de performance.
    /// </summary>
    /// <param name="options">Opções de configuração do DbContext.</param>
    /// <param name="user">Interface para obter dados do usuário autenticado.</param>
    /// <param name="configuration">Configurações da aplicação.</param>
    public PicoDoHorizonteDbContext(DbContextOptions<PicoDoHorizonteDbContext> options, 
                                     IUser? user = null,
                                     IConfiguration? configuration = null) : base(options)
    {
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        ChangeTracker.AutoDetectChangesEnabled = false;
        _user = user;
        _auditLogHabilitado = configuration?.GetValue<bool>("AuditLog:Habilitado") ?? false;
    }

    public DbSet<ProdutoModel> Produtos { get; set; }
    public DbSet<ImagemProdutoModel> ImagensProdutos { get; set; }
    public DbSet<CategoriaModel> Categorias { get; set; }
    public DbSet<UsuarioModel> Usuarios { get; set; }
    public DbSet<AuditLogModel> AuditLogs { get; set; }
    public DbSet<ProdutoAnalyticsModel> ProdutoAnalytics { get; set; }

    /// <summary>
    /// Configura o modelo de dados, aplicando mapeamentos e convenções globais.
    /// </summary>
    /// <param name="modelBuilder">Construtor de modelos do EF Core.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureDefaultStringColumnType(modelBuilder);
        ApplyMappingsFromAssembly(modelBuilder);
        DisableCascadeDelete(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    private void ConfigureDefaultStringColumnType(ModelBuilder modelBuilder)
    {
        var stringProperties = modelBuilder.Model.GetEntityTypes()
            .SelectMany(e => e.GetProperties().Where(p => p.ClrType == typeof(string)));

        foreach (var property in stringProperties)
        {
            property.SetColumnType("varchar(100)");
        }
    }

    private void ApplyMappingsFromAssembly(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PicoDoHorizonteDbContext).Assembly);
    }

    private void DisableCascadeDelete(ModelBuilder modelBuilder)
    {
        var foreignKeys = modelBuilder.Model.GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys());

        foreach (var relationship in foreignKeys)
        {
            relationship.DeleteBehavior = DeleteBehavior.ClientSetNull;
        }
    }

    /// <summary>
    /// Persiste as alterações no banco de dados de forma assíncrona.
    /// Implementa auditoria automática para entidades Added, Modified e Deleted (se habilitado).
    /// </summary>
    /// <param name="cancellationToken">Token de cancelamento da operação.</param>
    /// <returns>Número de registros afetados.</returns>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        if (!_auditLogHabilitado)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }

        var auditEntries = OnBeforeSaveChanges();
        var result = await base.SaveChangesAsync(cancellationToken);
        await OnAfterSaveChanges(auditEntries, cancellationToken);
        return result;
    }

    /// <summary>
    /// Captura as alterações antes de persistir no banco.
    /// </summary>
    private List<AuditEntry> OnBeforeSaveChanges()
    {
        ChangeTracker.DetectChanges();
        var auditEntries = new List<AuditEntry>();

        if (_user?.IsInRole("Admin") != true)
            return auditEntries;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is AuditLogModel ||
                entry.State == EntityState.Detached ||
                entry.State == EntityState.Unchanged)
                continue;

            var entityType = entry.Entity.GetType();
            bool deveAuditar = false;

            if (entityType == typeof(ProdutoModel) || entityType == typeof(CategoriaModel))
            {
                deveAuditar = true;
            }
            else if (entityType == typeof(UsuarioModel))
            {
                if (entry.State == EntityState.Modified)
                {
                    deveAuditar = true;
                }
            }

            if (!deveAuditar) continue;

            var auditEntry = new AuditEntry(entry)
            {
                Entidade = entityType.Name.Replace("Model", ""),
                UsuarioId = _user?.IsAuthenticated() == true ? _user.GetUserId() : Guid.Empty
            };

            if (entry.State != EntityState.Added && entry.Entity is Entity entity)
            {
                auditEntry.EntidadeId = entity.Id;
            }

            auditEntries.Add(auditEntry);

            switch (entry.State)
            {
                case EntityState.Added:
                    auditEntry.TipoAcao = "Adicionar";
                    break;
                case EntityState.Deleted:
                    auditEntry.TipoAcao = "Remover";
                    break;
                case EntityState.Modified:
                    auditEntry.TipoAcao = "Atualizar";
                    break;
            }

            PropertyValues? databaseValues = null;

            foreach (var property in entry.Properties)
            {
                string propertyName = property.Metadata.Name;
                if (property.Metadata.IsPrimaryKey()) continue;
                if (property.IsTemporary)
                {
                    auditEntry.TemporaryProperties.Add(property);
                    continue;
                }

                switch (entry.State)
                {
                    case EntityState.Added:
                        auditEntry.ValoresNovos[propertyName] = property.CurrentValue;
                        break;

                    case EntityState.Deleted:
                        auditEntry.ValoresAntigos[propertyName] = property.OriginalValue;
                        break;

                    case EntityState.Modified:
                        var original = property.OriginalValue;
                        var current = property.CurrentValue;

                        if (Equals(original, current) && property.IsModified)
                        {
                            if (databaseValues == null)
                            {
                                databaseValues = entry.GetDatabaseValues();
                            }

                            if (databaseValues != null)
                            {
                                original = databaseValues[propertyName];
                            }
                        }

                        if (property.IsModified && !Equals(original, current))
                        {
                            auditEntry.ValoresAntigos[propertyName] = original;
                            auditEntry.ValoresNovos[propertyName] = current;
                        }
                        break;
                }
            }
        }

        var logsValidos = new List<AuditEntry>();
        foreach (var auditEntry in auditEntries)
        {
            if (string.IsNullOrEmpty(auditEntry.TipoAcao)) continue;

            if (auditEntry.TipoAcao == "Atualizar" && auditEntry.ValoresNovos.Count == 0) continue;

            if (!auditEntry.HasTemporaryProperties)
            {
                AuditLogs.Add(auditEntry.ToAuditLog());
            }

            logsValidos.Add(auditEntry);
        }

        return logsValidos.Where(e => e.HasTemporaryProperties).ToList();
    }

    /// <summary>
    /// Processa entradas de auditoria com propriedades temporárias (ex: IDs gerados).
    /// </summary>
    /// <param name="auditEntries">Entradas de auditoria pendentes.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    private async Task OnAfterSaveChanges(List<AuditEntry> auditEntries, CancellationToken cancellationToken)
    {
        if (auditEntries.Count == 0)
            return;

        foreach (var auditEntry in auditEntries)
        {
            foreach (var prop in auditEntry.TemporaryProperties)
            {
                if (prop.Metadata.IsPrimaryKey())
                {
                    auditEntry.EntidadeId = (Guid)prop.CurrentValue!;
                }
                else
                {
                    auditEntry.ValoresNovos[prop.Metadata.Name] = prop.CurrentValue;
                }
            }

            if (!string.IsNullOrEmpty(auditEntry.TipoAcao))
            {
                AuditLogs.Add(auditEntry.ToAuditLog());
            }
        }

        await base.SaveChangesAsync(cancellationToken);
    }
}

/// <summary>
/// Classe auxiliar para captura temporária de dados de auditoria durante o SaveChanges.
/// </summary>
internal class AuditEntry
{
    public AuditEntry(EntityEntry entry)
    {
        Entry = entry;
    }

    public EntityEntry Entry { get; }
    public Guid UsuarioId { get; set; }
    public string Entidade { get; set; } = string.Empty;
    public Guid EntidadeId { get; set; }
    public string TipoAcao { get; set; } = string.Empty;
    public Dictionary<string, object?> ValoresAntigos { get; } = new();
    public Dictionary<string, object?> ValoresNovos { get; } = new();
    public List<PropertyEntry> TemporaryProperties { get; } = new();
    public bool HasTemporaryProperties => TemporaryProperties.Count > 0;

    /// <summary>
    /// Converte a entrada de auditoria para o modelo de persistência.
    /// </summary>
    public AuditLogModel ToAuditLog()
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = false,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        return new AuditLogModel
        {
            UsuarioId = UsuarioId,
            Entidade = Entidade,
            EntidadeId = EntidadeId,
            TipoAcao = TipoAcao,
            ValoresAntigos = ValoresAntigos.Count > 0 ? JsonSerializer.Serialize(ValoresAntigos, options) : null,
            ValoresNovos = ValoresNovos.Count > 0 ? JsonSerializer.Serialize(ValoresNovos, options) : null,
            DataExecucao = DateTime.UtcNow
        };
    }
}