using System.ComponentModel.DataAnnotations;

namespace PicoDoHorizonte.Api.DTOs.Auth;

/// <summary>
/// Modelo de entrada para validação do código MFA (Passo 2 do MFA).
/// </summary>
public class MfaValidationDTO
{
    /// <summary>
    /// E-mail do usuário que está tentando autenticar.
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [EmailAddress(ErrorMessage = "O campo {0} está em formato inválido")]
    public string Email { get; set; }

    /// <summary>
    /// Código de 6 dígitos enviado por e-mail/SMS.
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [StringLength(6, ErrorMessage = "O código MFA deve possuir {1} caracteres", MinimumLength = 6)]
    public string Codigo { get; set; }
}