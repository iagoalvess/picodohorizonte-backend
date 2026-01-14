using Microsoft.EntityFrameworkCore;
using PicoDoHorizonte.Business.Produto.Interfaces;
using PicoDoHorizonte.Business.Produto.Models;
using PicoDoHorizonte.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PicoDoHorizonte.Data.Repository.Produto
{
    public class ProdutoAnalyticsRepository : IProdutoAnalyticsRepository
    {
        private readonly PicoDoHorizonteDbContext _context;
        public ProdutoAnalyticsRepository(PicoDoHorizonteDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProdutoAnalyticsModel>> ObterPorProduto(Guid produtoId)
        {
            return await _context.ProdutoAnalytics.Where(a => a.ProdutoId == produtoId).ToListAsync();
        }

        public async Task Remover(Guid id)
        {
            var entity = await _context.ProdutoAnalytics.FindAsync(id);
            if (entity != null)
                _context.ProdutoAnalytics.Remove(entity);
        }

        public async Task RemoverPorProduto(Guid produtoId)
        {
            var analytics = _context.ProdutoAnalytics.Where(a => a.ProdutoId == produtoId);
            _context.ProdutoAnalytics.RemoveRange(analytics);
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}