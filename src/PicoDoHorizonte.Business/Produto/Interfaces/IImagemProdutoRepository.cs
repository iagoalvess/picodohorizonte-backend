using PicoDoHorizonte.Business.Produto.Models;

namespace PicoDoHorizonte.Business.Interfaces;

public interface IImagemProdutoRepository : IRepository<ImagemProdutoModel>
{
    Task<IEnumerable<ImagemProdutoModel>> ObterImagensPorProduto(Guid produtoId);
    Task<int> ObterQuantidadeImagensPorProduto(Guid produtoId);
}
