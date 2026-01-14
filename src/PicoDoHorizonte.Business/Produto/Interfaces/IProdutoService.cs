using PicoDoHorizonte.Business.Produto.Models;

namespace PicoDoHorizonte.Business.Produto.Interfaces;

public interface IProdutoService : IDisposable
{
    Task Adicionar(ProdutoModel produto);
    Task Atualizar(ProdutoModel produto);
    Task Remover(Guid id);
}