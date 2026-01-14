namespace PicoDoHorizonte.Api.DTOs.Auth;

/// <summary>
/// Modelo de resposta contendo o Token JWT e dados do usuário.
/// </summary>
public class UserTokenDTO
{
    /// <summary>
    /// Token de acesso JWT.
    /// </summary>
    public string AccessToken { get; set; }

    /// <summary>
    /// Data de expiração do token em segundos.
    /// </summary>
    public double ExpiresIn { get; set; }

    /// <summary>
    /// Dados básicos do usuário autenticado.
    /// </summary>
    public UserDTO UserToken { get; set; }
}

/// <summary>
/// Dados públicos do usuário para retorno na API.
/// </summary>
public class UserDTO
{
    /// <summary>
    /// ID do usuário.
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// E-mail do usuário.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Nome do usuário.
    /// </summary>
    public string Name { get; set; }
}