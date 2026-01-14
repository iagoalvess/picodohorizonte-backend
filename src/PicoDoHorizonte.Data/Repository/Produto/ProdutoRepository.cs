using Microsoft.EntityFrameworkCore;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Produto.Interfaces;
using PicoDoHorizonte.Business.Produto.Models;
using PicoDoHorizonte.Data.Context;
using System.Linq;

namespace PicoDoHorizonte.Data.Repository;

public class ProdutoRepository : Repository<ProdutoModel>, IProdutoRepository
{
    public ProdutoRepository(PicoDoHorizonteDbContext context) : base(context) { }

    public async Task<ProdutoModel> ObterProdutoComCategoria(Guid id)
    {
        return await Db.Produtos.AsNoTracking()
            .Include(c => c.Categoria)
            .Include(p => p.Imagens.OrderBy(i => i.Ordem))
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<ProdutoModel>> ObterProdutosComCategoria()
    {
        return await Db.Produtos.AsNoTracking()
            .Include(c => c.Categoria)
            .Include(p => p.Imagens.OrderBy(i => i.Ordem))
            .OrderBy(p => p.Nome)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProdutoModel>> ObterProdutosPorCategoria(Guid categoriaId)
    {
        return await Db.Produtos.AsNoTracking()
            .Include(p => p.Imagens.OrderBy(i => i.Ordem))
            .Where(p => p.CategoriaId == categoriaId)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<ProdutoModel?> ObterPorSlug(string slug)
    {
        return await Db.Produtos.AsNoTracking()
            .Include(c => c.Categoria)
            .Include(p => p.Imagens.OrderBy(i => i.Ordem))
            .FirstOrDefaultAsync(p => p.Slug == slug);
    }

    public async Task<IEnumerable<ProdutoModel>> ObterProdutosMaisPopulares(int quantidade)
    {
        // Considera o total de visualizações (pode ser adaptado para período)
        var query = Db.ProdutoAnalytics
            .Where(a => a.TipoEvento == TipoEventoAnalytics.Visualizacao)
            .GroupBy(a => a.ProdutoId)
            .Select(g => new { ProdutoId = g.Key, Visualizacoes = g.Count() })
            .OrderByDescending(x => x.Visualizacoes)
            .Take(quantidade);

        var topIds = await query.Select(x => x.ProdutoId).ToListAsync();
        var produtos = await Db.Produtos
            .Include(p => p.Categoria)
            .Include(p => p.Imagens.OrderBy(i => i.Ordem))
            .Where(p => topIds.Contains(p.Id))
            .ToListAsync();

        return topIds.Select(id => produtos.First(p => p.Id == id));
    }

    public override async Task Remover(Guid id)
    {
        // Remove analytics relacionados ao produto
        var analytics = Db.ProdutoAnalytics.Where(a => a.ProdutoId == id);
        Db.ProdutoAnalytics.RemoveRange(analytics);
        await base.Remover(id);
    }

    public async Task RegistrarEventoAnalytics(Guid produtoId, TipoEventoAnalytics tipoEvento)
    {
        var analytics = new ProdutoAnalyticsModel
        {
            Id = Guid.NewGuid(),
            ProdutoId = produtoId,
            DataEvento = DateTime.UtcNow,
            TipoEvento = tipoEvento
        };
        await Db.ProdutoAnalytics.AddAsync(analytics);
        await Db.SaveChangesAsync();
    }

    public async Task<IEnumerable<ProdutoAnalyticsModel>> ObterAnalyticsPorProduto(Guid produtoId)
    {
        return await Db.ProdutoAnalytics
            .Where(a => a.ProdutoId == produtoId)
            .OrderByDescending(a => a.DataEvento)
            .ToListAsync();
    }
}