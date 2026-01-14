using Microsoft.EntityFrameworkCore;
using PicoDoHorizonte.Business.AuditLog.Interfaces;
using PicoDoHorizonte.Business.AuditLog.Models;
using PicoDoHorizonte.Data.Context;

namespace PicoDoHorizonte.Data.Repository.AuditLog;

/// <summary>
/// Implementação do repositório de logs de auditoria.
/// Utiliza AsNoTracking para otimização de leitura em todas as consultas.
/// </summary>
public class AuditRepository : Repository<AuditLogModel>, IAuditRepository
{
    /// <summary>
    /// Inicializa o repositório de auditoria com o contexto de dados.
    /// </summary>
    /// <param name="db">Contexto do Entity Framework.</param>
    public AuditRepository(PicoDoHorizonteDbContext db) : base(db)
    {
    }

    /// <inheritdoc />
    public async Task<IEnumerable<AuditLogModel>> ObterPorEntidade(string entidade, Guid entidadeId)
    {
        return await DbSet
            .AsNoTracking()
            .Where(a => a.Entidade == entidade && a.EntidadeId == entidadeId)
            .OrderByDescending(a => a.DataExecucao)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<AuditLogModel>> ObterPorUsuario(Guid usuarioId)
    {
        return await DbSet
            .AsNoTracking()
            .Where(a => a.UsuarioId == usuarioId)
            .OrderByDescending(a => a.DataExecucao)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<AuditLogModel>> ObterPorPeriodo(DateTime dataInicio, DateTime dataFim)
    {
        return await DbSet
            .AsNoTracking()
            .Where(a => a.DataExecucao >= dataInicio && a.DataExecucao <= dataFim)
            .OrderByDescending(a => a.DataExecucao)
            .ToListAsync();
    }
}
