using PicoDoHorizonte.Business.AuditLog.Models;
using PicoDoHorizonte.Business.Interfaces;

namespace PicoDoHorizonte.Business.AuditLog.Interfaces;

/// <summary>
/// Interface específica para o repositório de logs de auditoria.
/// Estende operações básicas com métodos especializados para consulta de auditorias.
/// </summary>
public interface IAuditRepository : IRepository<AuditLogModel>
{
    /// <summary>
    /// Obtém todos os logs de auditoria relacionados a uma entidade específica.
    /// </summary>
    /// <param name="entidade">Nome da entidade.</param>
    /// <param name="entidadeId">Identificador da entidade.</param>
    /// <returns>Lista de logs de auditoria ordenados por data de execução.</returns>
    Task<IEnumerable<AuditLogModel>> ObterPorEntidade(string entidade, Guid entidadeId);

    /// <summary>
    /// Obtém todos os logs de auditoria de um usuário específico.
    /// </summary>
    /// <param name="usuarioId">Identificador do usuário.</param>
    /// <returns>Lista de logs de auditoria ordenados por data de execução.</returns>
    Task<IEnumerable<AuditLogModel>> ObterPorUsuario(Guid usuarioId);

    /// <summary>
    /// Obtém logs de auditoria dentro de um período específico.
    /// </summary>
    /// <param name="dataInicio">Data inicial do período.</param>
    /// <param name="dataFim">Data final do período.</param>
    /// <returns>Lista de logs de auditoria ordenados por data de execução.</returns>
    Task<IEnumerable<AuditLogModel>> ObterPorPeriodo(DateTime dataInicio, DateTime dataFim);
}
