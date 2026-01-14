using PicoDoHorizonte.Business.Produto.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PicoDoHorizonte.Business.Produto.Interfaces
{
    public interface IProdutoAnalyticsRepository : IDisposable
    {
        Task<IEnumerable<ProdutoAnalyticsModel>> ObterPorProduto(Guid produtoId);
        Task Remover(Guid id);
        Task RemoverPorProduto(Guid produtoId);
        Task SaveChanges();
    }
}