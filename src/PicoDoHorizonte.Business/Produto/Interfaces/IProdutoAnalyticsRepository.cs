using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Produto.Models;
using PicoDoHorizonte.Business.Produto.Models.Dashboard;

namespace PicoDoHorizonte.Business.Produto.Interfaces;

public interface IProdutoAnalyticsRepository : IRepository<ProdutoAnalyticsModel>
{
    Task<IEnumerable<ProdutoAnalyticsModel>> ObterPorProduto(Guid produtoId);
    Task<List<MetricaModel>> ObterTopProdutosPorEvento(TipoEventoAnalytics tipo);
    Task<List<MetricaTemporalModel>> ObterEvolucaoPorEvento(TipoEventoAnalytics tipo, int dias);
}