using PicoDoHorizonte.Business.Usuario.Models;

namespace PicoDoHorizonte.Business.Auth.Interfaces;

/// <summary>
/// Serviço responsável pela lógica de autenticação e segurança.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Valida as credenciais iniciais e gera o código MFA se correto.
    /// Retorna o usuário se as credenciais (email/senha) forem válidas.
    /// </summary>
    Task<UsuarioModel> AutenticarInicial(string email, string senha);

    /// <summary>
    /// Gera um token JWT de acesso final após validação do MFA.
    /// </summary>
    Task<string> GerarTokenJwt(UsuarioModel usuario);

    /// <summary>
    /// Verifica o código MFA e finaliza o login.
    /// </summary>
    Task<bool> ValidarMfa(string email, string codigo);

    /// <summary>
    /// Cria o usuário administrador inicial (Seed).
    /// </summary>
    Task RegistrarAdminInicial(UsuarioModel usuario, string senhaPlana);

    /// <summary>
    /// Atualiza o perfil do administrador logado.
    /// Valida a senha atual antes de permitir alterações.
    /// </summary>
    /// <param name="usuarioId">ID do usuário logado.</param>
    /// <param name="nome">Novo nome.</param>
    /// <param name="telefone">Novo telefone.</param>
    /// <param name="email">Novo e-mail.</param>
    /// <param name="senhaAtual">Senha atual para confirmação.</param>
    /// <param name="novaSenha">Nova senha (opcional).</param>
    /// <returns>Usuário atualizado ou null em caso de erro.</returns>
    Task<UsuarioModel?> AtualizarPerfil(Guid usuarioId, string nome, string telefone, string email, string senhaAtual, string? novaSenha);
}