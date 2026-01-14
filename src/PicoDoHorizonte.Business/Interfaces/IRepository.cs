using PicoDoHorizonte.Business.Models;
using System.Linq.Expressions;

namespace PicoDoHorizonte.Business.Interfaces;

/// <summary>
/// Interface genérica para definição de Repositórios com operações padrão de CRUD.
/// </summary>
/// <typeparam name="TEntity">Entidade que herda da classe base Entity.</typeparam>
public interface IRepository<TEntity> : IDisposable where TEntity : Entity
{
    /// <summary>
    /// Adiciona uma nova entidade ao contexto, sem persistir imediatamente no banco.
    /// </summary>
    /// <param name="entity">Objeto da entidade a ser adicionado.</param>
    Task Adicionar(TEntity entity);

    /// <summary>
    /// Obtém uma entidade específica pelo seu identificador único.
    /// </summary>
    /// <param name="id">Identificador único (GUID) da entidade.</param>
    /// <returns>A entidade encontrada ou null.</returns>
    Task<TEntity> ObterPorId(Guid id);

    /// <summary>
    /// Obtém uma lista contendo todas as entidades registradas.
    /// </summary>
    /// <returns>Lista de entidades.</returns>
    Task<List<TEntity>> ObterTodos();

    /// <summary>
    /// Atualiza o estado da entidade no contexto.
    /// </summary>
    /// <param name="entity">Entidade com os dados atualizados.</param>
    Task Atualizar(TEntity entity);

    /// <summary>
    /// Marca uma entidade para remoção baseada em seu ID.
    /// </summary>
    /// <param name="id">Identificador único da entidade a ser removida.</param>
    Task Remover(Guid id);

    /// <summary>
    /// Busca entidades que atendam a uma condição específica definida por uma expressão Lambda.
    /// </summary>
    /// <param name="predicate">Expressão lógica para filtro (ex: x => x.Ativo).</param>
    /// <returns>Coleção de entidades que atendem ao critério.</returns>
    Task<IEnumerable<TEntity>> Buscar(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Persiste todas as alterações pendentes no banco de dados.
    /// Deve ser chamado explicitamente para efetivar transações.
    /// </summary>
    /// <returns>Número de linhas afetadas no banco de dados.</returns>
    Task<int> SaveChanges();
}