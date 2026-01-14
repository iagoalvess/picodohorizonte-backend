using FluentValidation;
using FluentValidation.Results;
using PicoDoHorizonte.Business.Models;
using PicoDoHorizonte.Business.Notificacao.Interfaces;
using PicoDoHorizonte.Business.Notificacao.Models;

namespace PicoDoHorizonte.Business.Services;

/// <summary>
/// Classe base para serviços de domínio, facilitando validações e notificações.
/// </summary>
public abstract class BaseService
{
    private readonly INotificador _notificador;

    /// <summary>
    /// Construtor base que recebe o notificador.
    /// </summary>
    protected BaseService(INotificador notificador)
    {
        _notificador = notificador;
    }

    /// <summary>
    /// Dispara uma notificação de erro para o contexto da requisição.
    /// </summary>
    protected void Notificar(string mensagem)
    {
        _notificador.Handle(new NotificacaoModel(mensagem));
    }

    /// <summary>
    /// Notifica erros vindos da validação do FluentValidation.
    /// </summary>
    protected void Notificar(ValidationResult validationResult)
    {
        foreach (var error in validationResult.Errors)
        {
            Notificar(error.ErrorMessage);
        }
    }

    /// <summary>
    /// Executa a validação de uma entidade baseada em uma classe concreta de validação.
    /// </summary>
    protected bool ExecutarValidacao<TV, TE>(TV validacao, TE entidade)
        where TV : AbstractValidator<TE>
        where TE : Entity
    {
        var validator = validacao.Validate(entidade);

        if (validator.IsValid) return true;

        Notificar(validator);

        return false;
    }
}