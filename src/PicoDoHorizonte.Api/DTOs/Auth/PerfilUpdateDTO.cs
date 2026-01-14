using System.ComponentModel.DataAnnotations;

namespace PicoDoHorizonte.Api.DTOs.Auth;

/// <summary>
/// DTO para atualização do perfil do administrador.
/// </summary>
public class PerfilUpdateDTO
{
    /// <summary>
    /// Nome do administrador.
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [StringLength(100, ErrorMessage = "O campo {0} precisa ter entre {2} e {1} caracteres", MinimumLength = 2)]
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Telefone de contato.
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [Phone(ErrorMessage = "O campo {0} está em formato inválido")]
    [StringLength(20, ErrorMessage = "O campo {0} precisa ter no máximo {1} caracteres")]
    public string Telefone { get; set; } = string.Empty;

    /// <summary>
    /// E-mail do administrador.
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [EmailAddress(ErrorMessage = "O campo {0} está em formato inválido")]
    [StringLength(100, ErrorMessage = "O campo {0} precisa ter no máximo {1} caracteres")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Senha atual do usuário. Obrigatória para confirmar qualquer alteração.
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório para confirmar alterações")]
    [StringLength(100, ErrorMessage = "O campo {0} precisa ter entre {2} e {1} caracteres", MinimumLength = 6)]
    public string SenhaAtual { get; set; } = string.Empty;

    /// <summary>
    /// Nova senha (opcional). Preencha apenas se desejar alterar a senha.
    /// </summary>
    [StringLength(100, ErrorMessage = "O campo {0} precisa ter entre {2} e {1} caracteres", MinimumLength = 6)]
    public string? NovaSenha { get; set; }

    /// <summary>
    /// Confirmação da nova senha. Obrigatória se NovaSenha for preenchida.
    /// </summary>
    [Compare("NovaSenha", ErrorMessage = "As senhas não conferem")]
    public string? ConfirmacaoNovaSenha { get; set; }
}
