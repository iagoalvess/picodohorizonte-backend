using Microsoft.EntityFrameworkCore;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Models;
using PicoDoHorizonte.Data.Context;
using System.Linq.Expressions;

namespace PicoDoHorizonte.Data.Repository;

/// <summary>
/// Implementação abstrata e genérica do padrão Repository utilizando Entity Framework Core.
/// </summary>
/// <typeparam name="TEntity">Tipo da entidade gerenciada pelo repositório.</typeparam>
public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : Entity
{
    /// <summary>
    /// Contexto do banco de dados acessível para as classes filhas.
    /// </summary>
    protected readonly PicoDoHorizonteDbContext Db;

    /// <summary>
    /// DbSet específico da entidade TEntity.
    /// </summary>
    protected readonly DbSet<TEntity> DbSet;

    /// <summary>
    /// Inicializa o repositório injetando o contexto de dados.
    /// </summary>
    /// <param name="db">Contexto do Entity Framework.</param>
    protected Repository(PicoDoHorizonteDbContext db)
    {
        Db = db;
        DbSet = db.Set<TEntity>();
    }

    /// <summary>
    /// Busca entidades no banco de dados utilizando uma expressão de filtro.
    /// Utiliza AsNoTracking para otimização de leitura.
    /// </summary>
    /// <param name="predicate">Filtro LINQ.</param>
    /// <returns>Lista de entidades encontradas.</returns>
    public virtual async Task<IEnumerable<TEntity>> Buscar(Expression<Func<TEntity, bool>> predicate)
    {
        return await DbSet.AsNoTracking().Where(predicate).ToListAsync();
    }

    /// <summary>
    /// Obtém uma entidade pelo seu ID.
    /// </summary>
    /// <param name="id">Identificador único.</param>
    /// <returns>A entidade ou null.</returns>
    public virtual async Task<TEntity> ObterPorId(Guid id)
    {
        return await DbSet.FindAsync(id);
    }

    /// <summary>
    /// Obtém todos os registros da tabela correspondente.
    /// </summary>
    /// <returns>Lista completa de entidades.</returns>
    public virtual async Task<List<TEntity>> ObterTodos()
    {
        return await DbSet.ToListAsync();
    }

    /// <summary>
    /// Adiciona uma nova entidade ao contexto para posterior persistência.
    /// </summary>
    /// <param name="entity">Entidade a ser adicionada.</param>
    public virtual async Task Adicionar(TEntity entity)
    {
        await DbSet.AddAsync(entity);
    }

    /// <summary>
    /// Marca uma entidade como modificada no contexto.
    /// </summary>
    /// <param name="entity">Entidade atualizada.</param>
    public virtual async Task Atualizar(TEntity entity)
    {
        DbSet.Update(entity);
        await Task.CompletedTask;
    }

    /// <summary>
    /// Remove uma entidade do banco de dados instanciando um objeto leve apenas com o ID.
    /// </summary>
    /// <param name="id">ID da entidade a remover.</param>
    public virtual async Task Remover(Guid id)
    {
        var entity = CreateStubEntity(id);
        DbSet.Remove(entity);
        await Task.CompletedTask;
    }

    /// <summary>
    /// Persiste as mudanças no banco de dados.
    /// </summary>
    /// <returns>Inteiro representando o número de linhas afetadas.</returns>
    public async Task<int> SaveChanges()
    {
        return await Db.SaveChangesAsync();
    }

    /// <summary>
    /// Libera os recursos utilizados pelo contexto.
    /// </summary>
    public void Dispose()
    {
        Db?.Dispose();
        GC.SuppressFinalize(this);
    }

    private TEntity CreateStubEntity(Guid id)
    {
        var entity = Activator.CreateInstance<TEntity>();
        entity.Id = id;
        return entity;
    }
}