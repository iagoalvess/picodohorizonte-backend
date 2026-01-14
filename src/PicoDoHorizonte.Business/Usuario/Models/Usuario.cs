using PicoDoHorizonte.Business.Models;

namespace PicoDoHorizonte.Business.Usuario.Models;

/// <summary>
/// Representa um usuário do sistema (neste MVP, o Administrador).
/// </summary>
public class UsuarioModel : Entity
{
    public string Nome { get; set; }
    public string Email { get; set; }
    public string SenhaHash { get; set; }
    public string Telefone { get; set; }
    public string MfaCodigo { get; set; }
    public DateTime? MfaExpiracao { get; set; }

    /// <summary>
    /// Verifica se o código MFA informado é válido e não expirou.
    /// </summary>
    public bool ValidarMfa(string codigo)
    {
        if (string.IsNullOrEmpty(MfaCodigo) || !MfaExpiracao.HasValue) return false;

        return MfaCodigo == codigo && DateTime.UtcNow <= MfaExpiracao.Value;
    }

    /// <summary>
    /// Limpa os dados de MFA após uso com sucesso.
    /// </summary>
    public void LimparMfa()
    {
        MfaCodigo = null;
        MfaExpiracao = null;
    }
}