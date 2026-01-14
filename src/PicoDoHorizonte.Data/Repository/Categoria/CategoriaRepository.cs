using PicoDoHorizonte.Business.Categoria.Interfaces;
using PicoDoHorizonte.Business.Categoria.Models;
using PicoDoHorizonte.Data.Context;
using PicoDoHorizonte.Data.Repository;

namespace PicoDoHorizonte.Data.Categoria.Repository;

/// <summary>
/// Implementação concreta do repositório de categorias.
/// </summary>
public class CategoriaRepository : Repository<CategoriaModel>, ICategoriaRepository
{
    /// <summary>
    /// Inicializa o repositório passando o contexto para a classe base.
    /// </summary>
    public CategoriaRepository(PicoDoHorizonteDbContext context) : base(context)
    {
    }
}