using System.Security.Claims;

namespace PicoDoHorizonte.Business.Interfaces;

/// <summary>
/// Interface para abstrair o acesso aos dados do usuário logado, evitando dependência de HttpContext no Business.
/// </summary>
public interface IUser
{
    /// <summary>
    /// Nome do usuário autenticado.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Obtém o ID do usuário autenticado.
    /// </summary>
    Guid GetUserId();

    /// <summary>
    /// Obtém o e-mail do usuário autenticado.
    /// </summary>
    string GetUserEmail();

    /// <summary>
    /// Verifica se o usuário está autenticado.
    /// </summary>
    bool IsAuthenticated();

    /// <summary>
    /// Verifica se o usuário possui uma role específica.
    /// </summary>
    bool IsInRole(string role);

    /// <summary>
    /// Obtém as claims do usuário.
    /// </summary>
    IEnumerable<Claim> GetClaimsIdentity();
}