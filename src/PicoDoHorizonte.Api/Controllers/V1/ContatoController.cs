using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PicoDoHorizonte.Api.Configuration;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Notificacao.Interfaces;
using PicoDoHorizonte.Business.Usuario.Interfaces;

namespace PicoDoHorizonte.Api.Controllers.V1;

/// <summary>
/// Controlador responsável por informações públicas de contato.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contato")]
public class ContatoController : MainController
{
    private readonly IUsuarioRepository _usuarioRepository;

    /// <summary>
    /// Inicializa o controlador de contato.
    /// </summary>
    public ContatoController(INotificador notificador,
                             IUsuarioRepository usuarioRepository,
                             IUser user) : base(notificador, user)
    {
        _usuarioRepository = usuarioRepository;
    }

    /// <summary>
    /// Obtém o telefone de contato do administrador para WhatsApp.
    /// Endpoint público para uso no frontend.
    /// </summary>
    /// <returns>Telefone formatado para WhatsApp.</returns>
    [HttpGet("whatsapp")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitConfig.PolicyPublica)]
    public async Task<ActionResult<ContatoWhatsAppDTO>> ObterContatoWhatsApp()
    {
        var usuarios = await _usuarioRepository.ObterTodos();
        var admin = usuarios.FirstOrDefault();

        if (admin == null || string.IsNullOrEmpty(admin.Telefone))
        {
            return NotFound(new { message = "Contato não disponível." });
        }

        return CustomResponse(new ContatoWhatsAppDTO
        {
            Telefone = admin.Telefone,
            TelefoneFormatado = FormatarParaWhatsApp(admin.Telefone)
        });
    }

    /// <summary>
    /// Remove caracteres não numéricos e formata para link do WhatsApp.
    /// </summary>
    private static string FormatarParaWhatsApp(string telefone)
    {
        var apenasNumeros = new string(telefone.Where(char.IsDigit).ToArray());
        
        if (!apenasNumeros.StartsWith("55") && apenasNumeros.Length <= 11)
        {
            apenasNumeros = "55" + apenasNumeros;
        }

        return apenasNumeros;
    }
}

/// <summary>
/// DTO com informações de contato para WhatsApp.
/// </summary>
public class ContatoWhatsAppDTO
{
    /// <summary>
    /// Telefone no formato original cadastrado.
    /// </summary>
    public string Telefone { get; set; } = string.Empty;

    /// <summary>
    /// Telefone formatado para uso em links do WhatsApp (apenas números com código do país).
    /// Exemplo: "5531999999999"
    /// </summary>
    public string TelefoneFormatado { get; set; } = string.Empty;
}
