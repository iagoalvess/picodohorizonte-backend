namespace PicoDoHorizonte.Api.DTOs.Auth;

/// <summary>
/// DTO de resposta com os dados do perfil do usuário.
/// </summary>
public class PerfilDTO
{
    /// <summary>
    /// Identificador do usuário.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Nome do administrador.
    /// </summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// E-mail do administrador.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Telefone de contato.
    /// </summary>
    public string Telefone { get; set; } = string.Empty;
}
