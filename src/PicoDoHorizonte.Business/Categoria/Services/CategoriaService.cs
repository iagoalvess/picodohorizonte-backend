using PicoDoHorizonte.Business.Categoria.Interfaces;
using PicoDoHorizonte.Business.Categoria.Models;
using PicoDoHorizonte.Business.Notificacao.Interfaces;
using PicoDoHorizonte.Business.Services;
using PicoDoHorizonte.Business.Validations;
using PicoDoHorizonte.Business.Produto.Interfaces;

namespace PicoDoHorizonte.Business.Categoria.Services;

/// <summary>
/// Serviço de domínio responsável pelas regras de negócio de Categoria.
/// </summary>
public class CategoriaService : BaseService, ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;
    private readonly IProdutoRepository _produtoRepository;

    /// <summary>
    /// Inicializa o serviço injetando o repositório e o notificador.
    /// </summary>
    public CategoriaService(ICategoriaRepository categoriaRepository,
                            IProdutoRepository produtoRepository,
                            INotificador notificador) : base(notificador)
    {
        _categoriaRepository = categoriaRepository;
        _produtoRepository = produtoRepository;
    }

    /// <summary>
    /// Valida e adiciona uma nova categoria.
    /// </summary>
    public async Task Adicionar(CategoriaModel categoria)
    {
        if (!ExecutarValidacao(new CategoriaValidation(), categoria)) return;

        if (await CategoriaJaExiste(categoria)) return;

        await _categoriaRepository.Adicionar(categoria);
        await _categoriaRepository.SaveChanges();
    }

    /// <summary>
    /// Valida e atualiza uma categoria existente.
    /// </summary>
    public async Task Atualizar(CategoriaModel categoria)
    {
        if (!ExecutarValidacao(new CategoriaValidation(), categoria)) return;

        if (await CategoriaJaExiste(categoria)) return;

        await _categoriaRepository.Atualizar(categoria);
        await _categoriaRepository.SaveChanges();
    }

    /// <summary>
    /// Remove uma categoria.
    /// </summary>
    public async Task Remover(Guid id)
    {
        var produtosVinculados = await _produtoRepository.ObterProdutosPorCategoria(id);
        if (produtosVinculados.Any())
        {
            Notificar("Não é possível excluir a categoria pois existem produtos vinculados.");
            return;
        }
        await _categoriaRepository.Remover(id);
        await _categoriaRepository.SaveChanges();
    }

    /// <summary>
    /// Libera recursos.
    /// </summary>
    public void Dispose()
    {
        _categoriaRepository?.Dispose();
    }

    private async Task<bool> CategoriaJaExiste(CategoriaModel categoria)
    {
        var categoriaExistente = await _categoriaRepository.Buscar(c => c.Nome == categoria.Nome && c.Id != categoria.Id);

        if (!categoriaExistente.Any()) return false;

        Notificar("Já existe uma categoria com este nome informado.");
        return true;
    }
}