using Microsoft.Extensions.Configuration;
using PicoDoHorizonte.Business.Email.Interfaces;
using System.Net;
using System.Net.Mail;

namespace PicoDoHorizonte.Api.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task EnviarEmail(string emailDestino, string assunto, string mensagem)
    {
        var smtpUser = _configuration["Smtp:User"];
        var smtpPass = _configuration["Smtp:Password"];
        var smtpHost = _configuration["Smtp:Host"];
        var smtpPort = int.Parse(_configuration["Smtp:Port"]);

        using var client = new SmtpClient(smtpHost, smtpPort)
        {
            Credentials = new NetworkCredential(smtpUser, smtpPass),
            EnableSsl = true
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(smtpUser, "Pico do Horizonte"),
            Subject = assunto,
            Body = mensagem,
            IsBodyHtml = true
        };

        mailMessage.To.Add(emailDestino);

        await client.SendMailAsync(mailMessage);
    }
}