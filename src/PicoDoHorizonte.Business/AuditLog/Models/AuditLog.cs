using PicoDoHorizonte.Business.Models;

namespace PicoDoHorizonte.Business.AuditLog.Models;

/// <summary>
/// Entidade para registro de auditoria de operações realizadas no sistema.
/// Armazena informações sobre alterações em entidades, incluindo valores antigos e novos.
/// </summary>
public class AuditLogModel : Entity
{
    /// <summary>
    /// Identificador do usuário que executou a operação.
    /// </summary>
    public Guid UsuarioId { get; set; }

    /// <summary>
    /// Nome da entidade afetada pela operação (ex: "Produto", "Categoria").
    /// </summary>
    public string Entidade { get; set; } = string.Empty;

    /// <summary>
    /// Identificador da entidade afetada.
    /// </summary>
    public Guid EntidadeId { get; set; }

    /// <summary>
    /// Tipo da ação executada: "Adicionar", "Atualizar" ou "Remover".
    /// </summary>
    public string TipoAcao { get; set; } = string.Empty;

    /// <summary>
    /// Valores anteriores da entidade em formato JSON.
    /// Preenchido nas operações de atualização e remoção.
    /// </summary>
    public string? ValoresAntigos { get; set; }

    /// <summary>
    /// Valores novos da entidade em formato JSON.
    /// Preenchido nas operações de adição e atualização.
    /// </summary>
    public string? ValoresNovos { get; set; }

    /// <summary>
    /// Data e hora em que a operação foi executada.
    /// </summary>
    public DateTime DataExecucao { get; set; }

    /// <summary>
    /// Construtor padrão que inicializa a data de execução com o momento atual.
    /// </summary>
    public AuditLogModel()
    {
        DataExecucao = DateTime.UtcNow;
    }
}
