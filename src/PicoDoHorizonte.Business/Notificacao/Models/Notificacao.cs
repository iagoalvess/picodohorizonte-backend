namespace PicoDoHorizonte.Business.Notificacao.Models;

/// <summary>
/// Representa uma mensagem de erro ou validação de negócio.
/// </summary>
public class NotificacaoModel
{
    /// <summary>
    /// Mensagem descritiva do erro.
    /// </summary>
    public string Mensagem { get; }

    /// <summary>
    /// Cria uma nova instância de notificação com a mensagem fornecida.
    /// </summary>
    public NotificacaoModel(string mensagem)
    {
        Mensagem = mensagem;
    }
}