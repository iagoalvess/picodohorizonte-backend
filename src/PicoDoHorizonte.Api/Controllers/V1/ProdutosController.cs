using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PicoDoHorizonte.Api.Configuration;
using PicoDoHorizonte.Api.DTOs.Produto;
using PicoDoHorizonte.Api.Services;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Notificacao.Interfaces;
using PicoDoHorizonte.Business.Produto.Interfaces;
using PicoDoHorizonte.Business.Produto.Models;

namespace PicoDoHorizonte.Api.Controllers.V1;

/// <summary>
/// Controlador responsável pela gestão de produtos (bebidas).
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/produtos")]
public class ProdutosController : MainController
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly IProdutoService _produtoService;
    private readonly IImagemProdutoRepository _imagemProdutoRepository;
    private readonly IUploadService _uploadService;
    private readonly IMapper _mapper;

    private const int MaximoImagens = 4;

    public ProdutosController(INotificador notificador,
                              IUser user,
                              IProdutoRepository produtoRepository,
                              IProdutoService produtoService,
                              IImagemProdutoRepository imagemProdutoRepository,
                              IMapper mapper,
                              IUploadService uploadService) : base(notificador, user)
    {
        _produtoRepository = produtoRepository;
        _produtoService = produtoService;
        _imagemProdutoRepository = imagemProdutoRepository;
        _mapper = mapper;
        _uploadService = uploadService;
    }

    /// <summary>
    /// Lista todos os produtos cadastrados (Vitrine Pública).
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitConfig.PolicyPublica)]
    public async Task<IEnumerable<ProdutoDTO>> ObterTodos()
    {
        return _mapper.Map<IEnumerable<ProdutoDTO>>(await _produtoRepository.ObterProdutosComCategoria());
    }

    /// <summary>
    /// Obtém os detalhes de um produto específico (Vitrine Pública).
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitConfig.PolicyPublica)]
    public async Task<ActionResult<ProdutoDTO>> ObterPorId(Guid id)
    {
        var produto = _mapper.Map<ProdutoDTO>(await _produtoRepository.ObterProdutoComCategoria(id));

        if (produto == null) return NotFound();

        return produto;
    }

    /// <summary>
    /// Obtém um produto pela URL amigável (slug) para SEO.
    /// </summary>
    /// <param name="slug">Slug do produto (ex: cafe-premium).</param>
    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitConfig.PolicyPublica)]
    public async Task<ActionResult<ProdutoDTO>> ObterPorSlug(string slug)
    {
        var produto = await _produtoRepository.ObterPorSlug(slug);

        if (produto == null) return NotFound();

        return _mapper.Map<ProdutoDTO>(produto);
    }

    /// <summary>
    /// Registra uma visualização do produto para analytics.
    /// </summary>
    /// <param name="id">Identificador do produto.</param>
    [HttpPost("{id:guid}/visualizacao")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitConfig.PolicyVisualizacao)]
    public async Task<ActionResult> RegistrarVisualizacao(Guid id)
    {
        var produto = await _produtoRepository.ObterPorId(id);

        if (produto == null) return NotFound();

        await _produtoRepository.RegistrarEventoAnalytics(id, TipoEventoAnalytics.Visualizacao);

        return CustomResponse(new { message = "Visualização registrada com sucesso." });
    }

    /// <summary>
    /// Registra um interesse no produto (clique no botão WhatsApp) para analytics.
    /// </summary>
    /// <param name="id">Identificador do produto.</param>
    [HttpPost("{id:guid}/interesse")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitConfig.PolicyVisualizacao)]
    public async Task<ActionResult> RegistrarInteresse(Guid id)
    {
        var produto = await _produtoRepository.ObterPorId(id);

        if (produto == null) return NotFound();

        await _produtoRepository.RegistrarEventoAnalytics(id, TipoEventoAnalytics.Interesse);

        return CustomResponse(new { message = "Interesse registrado com sucesso." });
    }

    /// <summary>
    /// Adiciona um novo produto com upload de imagens (até 4).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<ProdutoDTO>> Adicionar([FromForm] ProdutoAdicionarDTO produtoDto)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        if (produtoDto.ImagensUpload == null || !produtoDto.ImagensUpload.Any())
        {
            NotificarErro("Pelo menos uma imagem do produto é obrigatória.");
            return CustomResponse(produtoDto);
        }

        if (produtoDto.ImagensUpload.Count > MaximoImagens)
        {
            NotificarErro($"O produto pode ter no máximo {MaximoImagens} imagens.");
            return CustomResponse(produtoDto);
        }

        var produto = _mapper.Map<ProdutoModel>(produtoDto);

        var ordem = 1;
        foreach (var imagemUpload in produtoDto.ImagensUpload)
        {
            var nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(imagemUpload.FileName)}";

            await _uploadService.UploadArquivo(imagemUpload, nomeArquivo);

            produto.Imagens.Add(new ImagemProdutoModel
            {
                Id = Guid.NewGuid(),
                NomeArquivo = nomeArquivo,
                Ordem = ordem++
            });
        }

        await _produtoService.Adicionar(produto);

        var produtoCriado = await _produtoRepository.ObterProdutoComCategoria(produto.Id);

        return CustomResponse(_mapper.Map<ProdutoDTO>(produtoCriado));
    }

    /// <summary>
    /// Atualiza os dados de um produto existente, incluindo adição/remoção de imagens.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<ProdutoDTO>> Atualizar(Guid id, [FromForm] ProdutoAtualizarDTO produtoDto)
    {
        if (id != produtoDto.Id)
        {
            NotificarErro("O id informado não é o mesmo que foi passado na query");
            return CustomResponse(produtoDto);
        }

        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var produtoAtualizacao = await _produtoRepository.ObterProdutoComCategoria(id);

        if (produtoAtualizacao == null) return NotFound();

        var imagensAtuais = produtoAtualizacao.Imagens?.Count ?? 0;
        var imagensRemover = produtoDto.ImagensRemover?.Count ?? 0;
        var imagensAdicionar = produtoDto.ImagensUpload?.Count ?? 0;
        var totalImagensAposAlteracao = imagensAtuais - imagensRemover + imagensAdicionar;

        if (totalImagensAposAlteracao > MaximoImagens)
        {
            NotificarErro($"O produto pode ter no máximo {MaximoImagens} imagens. Total após alteração: {totalImagensAposAlteracao}");
            return CustomResponse(produtoDto);
        }

        if (totalImagensAposAlteracao < 1)
        {
            NotificarErro("O produto deve ter pelo menos 1 imagem.");
            return CustomResponse(produtoDto);
        }

        if (produtoDto.ImagensRemover != null && produtoDto.ImagensRemover.Any())
        {
            foreach (var imagemId in produtoDto.ImagensRemover)
            {
                var imagemExistente = produtoAtualizacao.Imagens?.FirstOrDefault(i => i.Id == imagemId);

                if (imagemExistente != null)
                {
                    await _uploadService.DeletarArquivo(imagemExistente.NomeArquivo);

                    await _imagemProdutoRepository.Remover(imagemId);
                    produtoAtualizacao.Imagens.Remove(imagemExistente);
                }
            }
            await _imagemProdutoRepository.SaveChanges();
        }

        if (produtoDto.ImagensUpload != null && produtoDto.ImagensUpload.Any())
        {
            var ultimaOrdem = produtoAtualizacao.Imagens.Any() ? produtoAtualizacao.Imagens.Max(i => i.Ordem) : 0;

            foreach (var imagemUpload in produtoDto.ImagensUpload)
            {
                var nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(imagemUpload.FileName)}";

                await _uploadService.UploadArquivo(imagemUpload, nomeArquivo);

                var novaImagem = new ImagemProdutoModel
                {
                    Id = Guid.NewGuid(),
                    ProdutoId = id,
                    NomeArquivo = nomeArquivo,
                    Ordem = ++ultimaOrdem
                };

                await _imagemProdutoRepository.Adicionar(novaImagem);

                produtoAtualizacao.Imagens.Add(novaImagem);
            }
        }

        if (produtoDto.ImagensReordenar != null && produtoDto.ImagensReordenar.Any())
        {
            foreach (var itemOrdem in produtoDto.ImagensReordenar)
            {
                var imagemAlvo = produtoAtualizacao.Imagens?.FirstOrDefault(i => i.Id == itemOrdem.Id);

                if (imagemAlvo != null)
                {
                    imagemAlvo.Ordem = itemOrdem.Ordem;

                    await _imagemProdutoRepository.Atualizar(imagemAlvo);
                }
            }
        }

        if (produtoAtualizacao.Imagens != null && produtoAtualizacao.Imagens.Any())
        {
            var imagensOrdenadas = produtoAtualizacao.Imagens.OrderBy(i => i.Ordem).ToList();

            bool houveReordenacao = false;

            for (int i = 0; i < imagensOrdenadas.Count; i++)
            {
                var ordemCorreta = i + 1;

                if (imagensOrdenadas[i].Ordem != ordemCorreta)
                {
                    imagensOrdenadas[i].Ordem = ordemCorreta;

                    await _imagemProdutoRepository.Atualizar(imagensOrdenadas[i]);
                    houveReordenacao = true;
                }
            }

            if (houveReordenacao)
            {
                await _imagemProdutoRepository.SaveChanges();
            }
        }

        produtoAtualizacao.CategoriaId = produtoDto.CategoriaId;
        produtoAtualizacao.Nome = produtoDto.Nome;
        produtoAtualizacao.Descricao = produtoDto.Descricao;
        produtoAtualizacao.Valor = produtoDto.Valor;
        produtoAtualizacao.Volume = produtoDto.Volume;
        produtoAtualizacao.TeorAlcoolico = produtoDto.TeorAlcoolico;
        produtoAtualizacao.Ativo = produtoDto.Ativo;

        await _produtoService.Atualizar(produtoAtualizacao);

        var produtoAtualizado = await _produtoRepository.ObterProdutoComCategoria(id);

        return CustomResponse(_mapper.Map<ProdutoDTO>(produtoAtualizado));
    }

    /// <summary>
    /// Remove um produto do catálogo.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<ProdutoDTO>> Excluir(Guid id)
    {
        var produto = await _produtoRepository.ObterProdutoComCategoria(id);

        if (produto == null) return NotFound();

        if (produto.Imagens != null && produto.Imagens.Any())
        {
            foreach (var imagem in produto.Imagens)
            {
                await _uploadService.DeletarArquivo(imagem.NomeArquivo);
            }
        }

        await _produtoService.Remover(id);

        return CustomResponse(_mapper.Map<ProdutoDTO>(produto));
    }

    /// <summary>
    /// Retorna os 3 produtos mais populares ordenados por quantidade de visualizações.
    /// </summary>
    [HttpGet("populares")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitConfig.PolicyPublica)]
    public async Task<ActionResult> ObterMaisPopulares()
    {
        var produtos = await _produtoRepository.ObterProdutosMaisPopulares(3);
        return CustomResponse(_mapper.Map<IEnumerable<ProdutoDTO>>(produtos));
    }

    /// <summary>
    /// Retorna os eventos de analytics (visualizações e interesses) de um produto.
    /// </summary>
    [HttpGet("{id:guid}/analytics")]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult> ObterAnalyticsPorProduto(Guid id)
    {
        var produto = await _produtoRepository.ObterPorId(id);
        if (produto == null) return NotFound();

        var analytics = await _produtoRepository.ObterAnalyticsPorProduto(id);
        return CustomResponse(analytics.Select(a => new {
            a.Id,
            a.TipoEvento,
            a.DataEvento
        }));
    }
}