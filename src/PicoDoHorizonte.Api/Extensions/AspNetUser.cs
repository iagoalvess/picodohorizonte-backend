using PicoDoHorizonte.Business.Interfaces;
using System.Security.Claims;

namespace PicoDoHorizonte.Api.Extensions;

/// <summary>
/// Implementação da interface IUser utilizando o HttpContextAccessor.
/// </summary>
public class AspNetUser : IUser
{
    private readonly IHttpContextAccessor _accessor;

    /// <summary>
    /// Construtor que recebe o acessor de contexto HTTP.
    /// </summary>
    public AspNetUser(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    /// <summary>
    /// Nome do usuário extraído das Claims.
    /// </summary>
    public string Name => _accessor.HttpContext.User.Identity.Name;

    /// <summary>
    /// Obtém o ID do usuário (geralmente do claim 'sub' ou 'nameidentifier').
    /// </summary>
    public Guid GetUserId()
    {
        return IsAuthenticated() ? Guid.Parse(_accessor.HttpContext.User.GetUserId()) : Guid.Empty;
    }

    /// <summary>
    /// Obtém o e-mail do usuário das Claims.
    /// </summary>
    public string GetUserEmail()
    {
        return IsAuthenticated() ? _accessor.HttpContext.User.GetUserEmail() : "";
    }

    /// <summary>
    /// Verifica se há um usuário autenticado no contexto atual.
    /// </summary>
    public bool IsAuthenticated()
    {
        return _accessor.HttpContext.User.Identity.IsAuthenticated;
    }

    /// <summary>
    /// Verifica se o usuário pertence a uma role.
    /// </summary>
    public bool IsInRole(string role)
    {
        return _accessor.HttpContext.User.IsInRole(role);
    }

    /// <summary>
    /// Obtém todas as claims do usuário.
    /// </summary>
    public IEnumerable<Claim> GetClaimsIdentity()
    {
        return _accessor.HttpContext.User.Claims;
    }
}

/// <summary>
/// Classe de extensão para facilitar a leitura de Claims.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static string GetUserId(this ClaimsPrincipal principal)
    {
        if (principal == null)
        {
            throw new ArgumentException(nameof(principal));
        }

        var claim = principal.FindFirst(ClaimTypes.NameIdentifier);
        return claim?.Value;
    }

    public static string GetUserEmail(this ClaimsPrincipal principal)
    {
        if (principal == null)
        {
            throw new ArgumentException(nameof(principal));
        }

        var claim = principal.FindFirst(ClaimTypes.Email);
        return claim?.Value;
    }
}