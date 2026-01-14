using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PicoDoHorizonte.Api.Configuration;
using PicoDoHorizonte.Api.DTOs.Categorias;
using PicoDoHorizonte.Business.Categoria.Interfaces;
using PicoDoHorizonte.Business.Categoria.Models;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Notificacao.Interfaces;

namespace PicoDoHorizonte.Api.Controllers.V1;

/// <summary>
/// Controlador responsável pelo gerenciamento de Categorias (Versão 1.0).
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/categorias")]
public class CategoriasController : MainController
{
    private readonly ICategoriaRepository _categoriaRepository;
    private readonly ICategoriaService _categoriaService;
    private readonly IMapper _mapper;

    /// <summary>
    /// Inicializa uma nova instância do controlador de categorias.
    /// </summary>
    public CategoriasController(ICategoriaRepository categoriaRepository,
                                ICategoriaService categoriaService,
                                IMapper mapper,
                                INotificador notificador,
                                IUser user) : base(notificador, user)
    {
        _categoriaRepository = categoriaRepository;
        _categoriaService = categoriaService;
        _mapper = mapper;
    }

    /// <summary>
    /// Obtém todas as categorias cadastradas.
    /// </summary>
    /// <returns>Lista de categorias.</returns>
    [HttpGet]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitConfig.PolicyPublica)]
    public async Task<IEnumerable<CategoriaDTO>> ObterTodos()
    {
        var categorias = _mapper.Map<IEnumerable<CategoriaDTO>>(await _categoriaRepository.ObterTodos());
        return categorias;
    }

    /// <summary>
    /// Obtém uma categoria específica pelo seu ID.
    /// </summary>
    /// <param name="id">Identificador único da categoria.</param>
    /// <returns>Dados da categoria solicitada.</returns>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitConfig.PolicyPublica)]
    public async Task<ActionResult<CategoriaDTO>> ObterPorId(Guid id)
    {
        var categoria = _mapper.Map<CategoriaDTO>(await _categoriaRepository.ObterPorId(id));

        if (categoria == null) return NotFound();

        return categoria;
    }

    /// <summary>
    /// Adiciona uma nova categoria.
    /// </summary>
    /// <param name="categoriaViewModel">Dados da nova categoria.</param>
    /// <returns>Resposta padronizada com os dados da categoria criada.</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<CategoriaDTO>> Adicionar(CategoriaDTO categoriaDTO)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var categoria = _mapper.Map<CategoriaModel>(categoriaDTO);

        await _categoriaService.Adicionar(categoria);

        return CustomResponse(_mapper.Map<CategoriaDTO>(categoria));
    }

    /// <summary>
    /// Atualiza uma categoria existente.
    /// </summary>
    /// <param name="id">ID da categoria a ser atualizada.</param>
    /// <param name="categoriaViewModel">Novos dados da categoria.</param>
    /// <returns>Resposta padronizada indicando sucesso ou falha.</returns>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<CategoriaDTO>> Atualizar(Guid id, CategoriaDTO categoriaDTO)
    {
        if (id != categoriaDTO.Id)
        {
            NotificarErro("O id informado não é o mesmo que foi passado na query");
            return CustomResponse(categoriaDTO);
        }

        if (!ModelState.IsValid) return CustomResponse(ModelState);

        await _categoriaService.Atualizar(_mapper.Map<CategoriaModel>(categoriaDTO));

        return CustomResponse(categoriaDTO);
    }

    /// <summary>
    /// Remove uma categoria do sistema.
    /// </summary>
    /// <param name="id">ID da categoria a ser removida.</param>
    /// <returns>Resposta padronizada.</returns>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<CategoriaDTO>> Excluir(Guid id)
    {
        var categoriaDTO = await _categoriaRepository.ObterPorId(id);

        if (categoriaDTO == null) return NotFound();

        await _categoriaService.Remover(id);

        return CustomResponse(categoriaDTO);
    }
}