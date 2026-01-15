using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PicoDoHorizonte.Api.Configuration;
using PicoDoHorizonte.Api.DTOs.Dashboard;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Notificacao.Interfaces;
using PicoDoHorizonte.Business.Produto.Interfaces;
using PicoDoHorizonte.Business.Produto.Models;

namespace PicoDoHorizonte.Api.Controllers.V1;

[Authorize(Roles = "Admin")]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/dashboard")]
public class DashboardController : MainController
{
    private readonly IProdutoAnalyticsRepository _analyticsRepository;
    private readonly IMapper _mapper;

    public DashboardController(INotificador notificador,
                               IUser user,
                               IProdutoAnalyticsRepository analyticsRepository,
                               IMapper mapper) : base(notificador, user)
    {
        _analyticsRepository = analyticsRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Retorna os produtos com mais visualizações (Top 10).
    /// </summary>
    [HttpGet("visualizacoes-produtos")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<List<MetricaDTO>>> ObterTopVisualizacoes()
    {
        var dados = await _analyticsRepository.ObterTopProdutosPorEvento(TipoEventoAnalytics.Visualizacao);
        return CustomResponse(_mapper.Map<List<MetricaDTO>>(dados));
    }

    /// <summary>
    /// Retorna a evolução de visualizações no tempo.
    /// </summary>
    /// <param name="dias">Período em dias (ex: 7, 30, 365). Padrão: 7.</param>
    [HttpGet("visualizacoes-tempo")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<List<MetricaTemporalDTO>>> ObterVisualizacoesTempo([FromQuery] int dias = 7)
    {
        var dados = await _analyticsRepository.ObterEvolucaoPorEvento(TipoEventoAnalytics.Visualizacao, dias);
        return CustomResponse(_mapper.Map<List<MetricaTemporalDTO>>(dados));
    }

    /// <summary>
    /// Retorna os produtos com mais interesses/cliques (Top 10).
    /// </summary>
    [HttpGet("interesses-produtos")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<List<MetricaDTO>>> ObterTopInteresses()
    {
        var dados = await _analyticsRepository.ObterTopProdutosPorEvento(TipoEventoAnalytics.Interesse);
        return CustomResponse(_mapper.Map<List<MetricaDTO>>(dados));
    }

    /// <summary>
    /// Retorna a evolução de interesses no tempo.
    /// </summary>
    /// <param name="dias">Período em dias (ex: 7, 30, 365). Padrão: 7.</param>
    [HttpGet("interesses-tempo")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<List<MetricaTemporalDTO>>> ObterInteressesTempo([FromQuery] int dias = 7)
    {
        var dados = await _analyticsRepository.ObterEvolucaoPorEvento(TipoEventoAnalytics.Interesse, dias);
        return CustomResponse(_mapper.Map<List<MetricaTemporalDTO>>(dados));
    }
}