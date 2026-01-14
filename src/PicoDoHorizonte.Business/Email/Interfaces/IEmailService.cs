namespace PicoDoHorizonte.Business.Email.Interfaces;

/// <summary>
/// Contrato para envio de e-mails transacionais (MFA, Recuperação de Senha).
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Envia um e-mail de texto simples ou HTML.
    /// </summary>
    /// <param name="emailDestino">E-mail do destinatário.</param>
    /// <param name="assunto">Assunto da mensagem.</param>
    /// <param name="mensagem">Corpo da mensagem.</param>
    Task EnviarEmail(string emailDestino, string assunto, string mensagem);
}