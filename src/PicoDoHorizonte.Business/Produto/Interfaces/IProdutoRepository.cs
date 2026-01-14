using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Produto.Models;

namespace PicoDoHorizonte.Business.Produto.Interfaces;

public interface IProdutoRepository : IRepository<ProdutoModel>
{
    Task<IEnumerable<ProdutoModel>> ObterProdutosPorCategoria(Guid categoriaId);
    Task<IEnumerable<ProdutoModel>> ObterProdutosComCategoria();
    Task<ProdutoModel> ObterProdutoComCategoria(Guid id);

    /// <summary>
    /// Obtém um produto pelo seu slug (URL amigável).
    /// </summary>
    /// <param name="slug">Slug do produto.</param>
    /// <returns>Produto encontrado ou null.</returns>
    Task<ProdutoModel?> ObterPorSlug(string slug);

    /// <summary>
    /// Registra um evento de analytics (visualização ou interesse) para o produto.
    /// </summary>
    Task RegistrarEventoAnalytics(Guid produtoId, TipoEventoAnalytics tipoEvento);

    /// <summary>
    /// Retorna os produtos mais populares ordenados por quantidade de visualizações.
    /// </summary>
    /// <param name="quantidade">Quantidade de produtos a retornar.</param>
    Task<IEnumerable<ProdutoModel>> ObterProdutosMaisPopulares(int quantidade);

    /// <summary>
    /// Retorna todos os eventos de analytics de um produto.
    /// </summary>
    Task<IEnumerable<ProdutoAnalyticsModel>> ObterAnalyticsPorProduto(Guid produtoId);
}