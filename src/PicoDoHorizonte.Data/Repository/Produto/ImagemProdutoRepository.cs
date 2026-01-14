using Microsoft.EntityFrameworkCore;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Produto.Models;
using PicoDoHorizonte.Data.Context;

namespace PicoDoHorizonte.Data.Repository;

public class ImagemProdutoRepository : Repository<ImagemProdutoModel>, IImagemProdutoRepository
{
    public ImagemProdutoRepository(PicoDoHorizonteDbContext context) : base(context) { }

    public async Task<IEnumerable<ImagemProdutoModel>> ObterImagensPorProduto(Guid produtoId)
    {
        return await Db.ImagensProdutos.AsNoTracking()
            .Where(i => i.ProdutoId == produtoId)
            .OrderBy(i => i.Ordem)
            .ToListAsync();
    }

    public async Task<int> ObterQuantidadeImagensPorProduto(Guid produtoId)
    {
        return await Db.ImagensProdutos.AsNoTracking()
            .CountAsync(i => i.ProdutoId == produtoId);
    }
}
