using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Notificacao.Interfaces;
using PicoDoHorizonte.Business.Notificacao.Models;

namespace PicoDoHorizonte.Api.Controllers;

/// <summary>
/// Controlador base que centraliza a lógica de resposta padrão da API.
/// </summary>
[ApiController]
public abstract class MainController : ControllerBase
{
    private readonly INotificador _notificador;

    /// <summary>
    /// Usuário autenticado (disponível para classes filhas).
    /// </summary>
    public readonly IUser AppUser;

    /// <summary>
    /// Construtor protegido para injeção de dependências básicas.
    /// </summary>
    protected MainController(INotificador notificador, IUser appUser)
    {
        _notificador = notificador;
        AppUser = appUser;
    }

    /// <summary>
    /// Verifica se existem notificações de erro no contexto.
    /// </summary>
    protected bool OperacaoValida()
    {
        return !_notificador.TemNotificacao();
    }

    /// <summary>
    /// Retorna uma resposta formatada padronizada (Envelope).
    /// </summary>
    /// <param name="result">Objeto de resultado (opcional).</param>
    protected ActionResult CustomResponse(object result = null)
    {
        if (OperacaoValida())
        {
            return Ok(new
            {
                success = true,
                data = result
            });
        }

        return BadRequest(new
        {
            success = false,
            errors = _notificador.ObterNotificacoes().Select(n => n.Mensagem)
        });
    }

    /// <summary>
    /// Valida o ModelState e, se inválido, notifica os erros antes de responder.
    /// </summary>
    protected ActionResult CustomResponse(ModelStateDictionary modelState)
    {
        if (!modelState.IsValid)
        {
            NotificarErroModelInvalida(modelState);
        }

        return CustomResponse();
    }

    /// <summary>
    /// Extrai erros do ModelState e os repassa ao Notificador.
    /// </summary>
    protected void NotificarErroModelInvalida(ModelStateDictionary modelState)
    {
        var erros = modelState.Values.SelectMany(e => e.Errors);
        foreach (var erro in erros)
        {
            var erroMsg = erro.Exception == null ? erro.ErrorMessage : erro.Exception.Message;
            NotificarErro(erroMsg);
        }
    }

    /// <summary>
    /// Adiciona uma notificação de erro manualmente.
    /// </summary>
    protected void NotificarErro(string mensagem)
    {
        _notificador.Handle(new NotificacaoModel(mensagem));
    }
}