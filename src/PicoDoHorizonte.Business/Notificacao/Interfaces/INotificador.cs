using PicoDoHorizonte.Business.Notificacao.Models;

namespace PicoDoHorizonte.Business.Notificacao.Interfaces;

/// <summary>
/// Interface responsável por gerenciar as notificações de erro durante o fluxo da requisição.
/// Deve ser registrada como Scoped.
/// </summary>
public interface INotificador
{
    /// <summary>
    /// Verifica se existem notificações pendentes.
    /// </summary>
    bool TemNotificacao();

    /// <summary>
    /// Obtém a lista de todas as notificações registradas.
    /// </summary>
    List<NotificacaoModel> ObterNotificacoes();

    /// <summary>
    /// Adiciona uma nova notificação ao contexto.
    /// </summary>
    void Handle(NotificacaoModel notificacao);
}