using PicoDoHorizonte.Business.Models;
using PicoDoHorizonte.Business.Produto.Models;
using System;

namespace PicoDoHorizonte.Business.Produto.Models
{
    /// <summary>
    /// Representa um evento de analytics (visualização ou interesse) de um produto.
    /// </summary>
    public class ProdutoAnalyticsModel : Entity
    {
        public Guid ProdutoId { get; set; }
        public ProdutoModel Produto { get; set; }
        public DateTime DataEvento { get; set; }
        public TipoEventoAnalytics TipoEvento { get; set; }
    }

    public enum TipoEventoAnalytics
    {
        Visualizacao = 1,
        Interesse = 2
    }
}
