using PicoDoHorizonte.Business.Notificacao.Interfaces;
using PicoDoHorizonte.Business.Notificacao.Models;

namespace PicoDoHorizonte.Business.Notificacao;

/// <summary>
/// Implementação concreta do gerenciador de notificações.
/// </summary>
public class Notificador : INotificador
{
    private List<NotificacaoModel> _notificacoes;

    /// <summary>
    /// Inicializa a lista de notificações.
    /// </summary>
    public Notificador()
    {
        _notificacoes = new List<NotificacaoModel>();
    }

    /// <summary>
    /// Adiciona uma nova notificação à lista.
    /// </summary>
    public void Handle(NotificacaoModel notificacao)
    {
        _notificacoes.Add(notificacao);
    }

    /// <summary>
    /// Retorna todas as notificações armazenadas.
    /// </summary>
    public List<NotificacaoModel> ObterNotificacoes()
    {
        return _notificacoes;
    }

    /// <summary>
    /// Verifica se há alguma notificação na lista.
    /// </summary>
    public bool TemNotificacao()
    {
        return _notificacoes.Any();
    }
}

