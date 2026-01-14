using PicoDoHorizonte.Business.Extensions;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Notificacao.Interfaces;
using PicoDoHorizonte.Business.Produto.Interfaces;
using PicoDoHorizonte.Business.Produto.Models;
using PicoDoHorizonte.Business.Produto.Validations;
using PicoDoHorizonte.Business.Services;

namespace PicoDoHorizonte.Business.Produto.Services;

public class ProdutoService : BaseService, IProdutoService
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly IImagemProdutoRepository _imagemProdutoRepository;
    private readonly IProdutoAnalyticsRepository _produtoAnalyticsRepository;

    public ProdutoService(IProdutoRepository produtoRepository,
                          IImagemProdutoRepository imagemProdutoRepository,
                          IProdutoAnalyticsRepository produtoAnalyticsRepository,
                          INotificador notificador) : base(notificador)
    {
        _produtoRepository = produtoRepository;
        _imagemProdutoRepository = imagemProdutoRepository;
        _produtoAnalyticsRepository = produtoAnalyticsRepository;
    }

    public async Task Adicionar(ProdutoModel produto)
    {
        if (!ExecutarValidacao(new ProdutoValidation(), produto)) return;

        produto.Slug = produto.Nome.GenerateSlug();

        await _produtoRepository.Adicionar(produto);
        await _produtoRepository.SaveChanges();
    }

    public async Task Atualizar(ProdutoModel produto)
    {
        if (!ExecutarValidacao(new ProdutoValidation(), produto)) return;

        produto.Slug = produto.Nome.GenerateSlug();

        await _produtoRepository.Atualizar(produto);
        await _produtoRepository.SaveChanges();
    }

    public async Task Remover(Guid id)
    {
        var analytics = await _produtoAnalyticsRepository.ObterPorProduto(id);
        foreach (var analytic in analytics)
        {
            await _produtoAnalyticsRepository.Remover(analytic.Id);
        }
        await _produtoAnalyticsRepository.SaveChanges();

        var imagens = await _imagemProdutoRepository.ObterImagensPorProduto(id);
        foreach (var imagem in imagens)
        {
            await _imagemProdutoRepository.Remover(imagem.Id);
        }
        await _imagemProdutoRepository.SaveChanges();

        await _produtoRepository.Remover(id);
        await _produtoRepository.SaveChanges();
    }

    public void Dispose()
    {
        _produtoRepository?.Dispose();
        _imagemProdutoRepository?.Dispose();
    }
}