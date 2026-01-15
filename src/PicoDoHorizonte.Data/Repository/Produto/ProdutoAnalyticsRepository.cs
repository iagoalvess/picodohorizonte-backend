using Microsoft.EntityFrameworkCore;
using PicoDoHorizonte.Business.Produto.Interfaces;
using PicoDoHorizonte.Business.Produto.Models;
using PicoDoHorizonte.Business.Produto.Models.Dashboard;
using PicoDoHorizonte.Data.Context;

namespace PicoDoHorizonte.Data.Repository.Produto;

public class ProdutoAnalyticsRepository : Repository<ProdutoAnalyticsModel>, IProdutoAnalyticsRepository
{
    public ProdutoAnalyticsRepository(PicoDoHorizonteDbContext context) : base(context) { }

    public async Task<IEnumerable<ProdutoAnalyticsModel>> ObterPorProduto(Guid produtoId)
    {
        return await DbSet.AsNoTracking()
            .Where(p => p.ProdutoId == produtoId)
            .OrderByDescending(p => p.DataEvento)
            .ToListAsync();
    }

    /// <summary>
    /// Retorna os top 10 produtos com mais eventos do tipo especificado.
    /// Útil para Gráficos de Pizza/Barra.
    /// </summary>
    public async Task<List<MetricaModel>> ObterTopProdutosPorEvento(TipoEventoAnalytics tipo)
    {
        return await DbSet
            .AsNoTracking()
            .Where(a => a.TipoEvento == tipo)
            .Include(a => a.Produto)
            .GroupBy(a => a.Produto.Nome)
            .Select(g => new MetricaModel
            {
                Label = g.Key,
                Valor = g.Count()
            })
            .OrderByDescending(x => x.Valor)
            .Take(10)
            .ToListAsync();
    }

    /// <summary>
    /// Retorna a evolução temporal dos eventos (agrupado por dia).
    /// Útil para Gráficos de Linha.
    /// </summary>
    public async Task<List<MetricaTemporalModel>> ObterEvolucaoPorEvento(TipoEventoAnalytics tipo, int dias)
    {
        var dataInicio = DateTime.UtcNow.Date.AddDays(-dias);

        return await DbSet
            .AsNoTracking()
            .Where(a => a.TipoEvento == tipo && a.DataEvento >= dataInicio)
            .GroupBy(a => a.DataEvento.Date)
            .Select(g => new MetricaTemporalModel
            {
                Data = g.Key,
                Valor = g.Count()
            })
            .OrderBy(x => x.Data)
            .ToListAsync();
    }
}