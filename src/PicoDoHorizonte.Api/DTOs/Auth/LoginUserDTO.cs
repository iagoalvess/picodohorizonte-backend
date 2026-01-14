using System.ComponentModel.DataAnnotations;

namespace PicoDoHorizonte.Api.DTOs.Auth;

/// <summary>
/// Modelo de entrada para o login inicial (Passo 1 do MFA).
/// </summary>
public class LoginUserDTO
{
    /// <summary>
    /// E-mail do usuário. Obrigatório e deve ser um e-mail válido.
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [EmailAddress(ErrorMessage = "O campo {0} está em formato inválido")]
    public string Email { get; set; }

    /// <summary>
    /// Senha do usuário. Obrigatória.
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [StringLength(100, ErrorMessage = "O campo {0} precisa ter entre {2} e {1} caracteres", MinimumLength = 6)]
    public string Password { get; set; }
}