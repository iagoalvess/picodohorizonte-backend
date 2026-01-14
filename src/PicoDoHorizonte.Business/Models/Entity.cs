namespace PicoDoHorizonte.Business.Models;

/// <summary>
/// Classe base abstrata para todas as entidades do sistema.
/// Garante a existência de um identificador único.
/// </summary>
public abstract class Entity
{
    /// <summary>
    /// Identificador único universal da entidade.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Construtor protegido para inicialização do ID.
    /// </summary>
    protected Entity()
    {
        Id = Guid.NewGuid();
    }
}