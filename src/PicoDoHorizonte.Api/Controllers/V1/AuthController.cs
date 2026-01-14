using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PicoDoHorizonte.Api.Configuration;
using PicoDoHorizonte.Api.DTOs.Auth;
using PicoDoHorizonte.Business.Auth.Interfaces;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Notificacao.Interfaces;
using PicoDoHorizonte.Business.Usuario.Interfaces;

namespace PicoDoHorizonte.Api.Controllers.V1;

/// <summary>
/// Controlador responsável pelos fluxos de autenticação e registro.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthController : MainController
{
    private readonly IAuthService _authService;
    private readonly IUsuarioRepository _usuarioRepository;

    /// <summary>
    /// Inicializa o controlador de autenticação.
    /// </summary>
    public AuthController(INotificador notificador,
                          IAuthService authService,
                          IUsuarioRepository usuarioRepository,
                          IUser user) : base(notificador, user)
    {
        _authService = authService;
        _usuarioRepository = usuarioRepository;
    }

    /// <summary>
    /// Realiza o login inicial (Passo 1). Verifica credenciais e envia código MFA.
    /// </summary>
    /// <param name="loginUser">Dados de login (Email/Senha).</param>
    /// <returns>Sucesso se as credenciais estiverem corretas (código enviado).</returns>
    [HttpPost("login")]
    [EnableRateLimiting(RateLimitConfig.PolicyAuth)]
    public async Task<ActionResult> Login(LoginUserDTO loginUser)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var result = await _authService.AutenticarInicial(loginUser.Email, loginUser.Password);

        if (result == null) return CustomResponse();

        return CustomResponse(new { message = "Código MFA enviado para o e-mail cadastrado." });
    }

    /// <summary>
    /// Valida o código MFA e gera o Token JWT (Passo 2).
    /// </summary>
    /// <param name="mfaValidation">E-mail e código MFA recebido.</param>
    /// <returns>Token JWT de acesso.</returns>
    [HttpPost("verify-mfa")]
    [EnableRateLimiting(RateLimitConfig.PolicyAuth)]
    public async Task<ActionResult<UserTokenDTO>> VerifyMfa(MfaValidationDTO mfaValidation)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var sucesso = await _authService.ValidarMfa(mfaValidation.Email, mfaValidation.Codigo);

        if (!sucesso) return CustomResponse();

        var usuario = await _usuarioRepository.ObterPorEmail(mfaValidation.Email);
        var token = await _authService.GerarTokenJwt(usuario);

        var response = new UserTokenDTO
        {
            AccessToken = token,
            ExpiresIn = TimeSpan.FromHours(2).TotalSeconds,
            UserToken = new UserDTO
            {
                Id = usuario.Id.ToString(),
                Email = usuario.Email,
                Name = usuario.Nome
            }
        };

        return CustomResponse(response);
    }

    /// <summary>
    /// Obtém os dados do perfil do usuário logado.
    /// </summary>
    /// <returns>Dados do perfil.</returns>
    [HttpGet("profile")]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<PerfilDTO>> ObterPerfil()
    {
        var usuarioId = AppUser.GetUserId();
        var usuario = await _usuarioRepository.ObterPorId(usuarioId);

        if (usuario == null) return NotFound();

        return CustomResponse(new PerfilDTO
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Telefone = usuario.Telefone
        });
    }

    /// <summary>
    /// Atualiza o perfil do administrador logado.
    /// Requer a senha atual para confirmar alterações.
    /// Retorna um novo Token JWT se e-mail ou nome forem alterados.
    /// </summary>
    /// <param name="perfilUpdate">Dados do perfil a serem atualizados.</param>
    /// <returns>Novo token JWT com as claims atualizadas.</returns>
    [HttpPut("profile")]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting(RateLimitConfig.PolicyAdmin)]
    public async Task<ActionResult<UserTokenDTO>> AtualizarPerfil(PerfilUpdateDTO perfilUpdate)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var usuarioId = AppUser.GetUserId();

        var usuarioAtualizado = await _authService.AtualizarPerfil(
            usuarioId,
            perfilUpdate.Nome,
            perfilUpdate.Telefone,
            perfilUpdate.Email,
            perfilUpdate.SenhaAtual,
            perfilUpdate.NovaSenha);

        if (usuarioAtualizado == null) return CustomResponse();

        var token = await _authService.GerarTokenJwt(usuarioAtualizado);

        var response = new UserTokenDTO
        {
            AccessToken = token,
            ExpiresIn = TimeSpan.FromHours(2).TotalSeconds,
            UserToken = new UserDTO
            {
                Id = usuarioAtualizado.Id.ToString(),
                Email = usuarioAtualizado.Email,
                Name = usuarioAtualizado.Nome
            }
        };

        return CustomResponse(response);
    }
}