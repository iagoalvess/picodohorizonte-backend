using PicoDoHorizonte.Business.Categoria.Models;

namespace PicoDoHorizonte.Business.Categoria.Interfaces;

/// <summary>
/// Contrato para serviços de domínio relacionados a Categorias.
/// </summary>
public interface ICategoriaService : IDisposable
{
    /// <summary>
    /// Adiciona uma nova categoria após validar regras de negócio.
    /// </summary>
    Task Adicionar(CategoriaModel categoria);

    /// <summary>
    /// Atualiza uma categoria existente após validar regras de negócio.
    /// </summary>
    Task Atualizar(CategoriaModel categoria);

    /// <summary>
    /// Remove uma categoria se possível.
    /// </summary>
    Task Remover(Guid id);
}