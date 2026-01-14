using Isopoh.Cryptography.Argon2;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PicoDoHorizonte.Business.Auth.Interfaces;
using PicoDoHorizonte.Business.Email.Interfaces;
using PicoDoHorizonte.Business.Notificacao.Interfaces;
using PicoDoHorizonte.Business.Usuario.Interfaces;
using PicoDoHorizonte.Business.Usuario.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PicoDoHorizonte.Business.Services;

/// <summary>
/// Serviço de domínio responsável pela lógica de autenticação, criptografia e tokens.
/// </summary>
public class AuthService : BaseService, IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;

    /// <summary>
    /// Inicializa o serviço de autenticação com suas dependências.
    /// </summary>
    /// <param name="usuarioRepository">Repositório de acesso aos dados do usuário.</param>
    /// <param name="notificador">Manipulador de notificações de erro.</param>
    /// <param name="configuration">Configurações da aplicação (appsettings).</param>
    public AuthService(IUsuarioRepository usuarioRepository,
                       INotificador notificador,
                       IConfiguration configuration,
                       IEmailService emailService) : base(notificador)
    {
        _usuarioRepository = usuarioRepository;
        _configuration = configuration;
        _emailService = emailService;
    }

    /// <summary>
    /// Valida as credenciais básicas (Email/Senha) e inicia o fluxo de MFA.
    /// </summary>
    /// <param name="email">E-mail do usuário.</param>
    /// <param name="senha">Senha em texto plano.</param>
    /// <returns>O objeto Usuário com o MFA configurado ou null em caso de falha.</returns>
    public async Task<UsuarioModel> AutenticarInicial(string email, string senha)
    {
        var usuario = await _usuarioRepository.ObterPorEmail(email);

        if (CredenciaisInvalidas(usuario, senha))
        {
            Notificar("Usuário ou Senha incorretos.");
            return null;
        }

        await GerarEConfigurarMfa(usuario);

        return usuario;
    }

    /// <summary>
    /// Valida o código de autenticação de dois fatores.
    /// </summary>
    /// <param name="email">E-mail do usuário que está autenticando.</param>
    /// <param name="codigo">Código de 6 dígitos informado.</param>
    /// <returns>Verdadeiro se o código for válido, Falso caso contrário.</returns>
    public async Task<bool> ValidarMfa(string email, string codigo)
    {
        var usuario = await _usuarioRepository.ObterPorEmail(email);

        if (MfaInvalido(usuario, codigo))
        {
            Notificar("Código MFA inválido ou expirado.");
            return false;
        }

        await FinalizarLoginMfa(usuario);
        return true;
    }

    /// <summary>
    /// Gera o token JWT de acesso com base nas claims do usuário.
    /// </summary>
    /// <param name="usuario">Usuário autenticado.</param>
    /// <returns>String contendo o Token JWT assinado.</returns>
    public async Task<string> GerarTokenJwt(UsuarioModel usuario)
    {
        var tokenDescriptor = CriarDescriptorToken(usuario);
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }

    /// <summary>
    /// Registra o primeiro administrador do sistema criptografando a senha.
    /// </summary>
    /// <param name="usuario">Entidade usuário preenchida.</param>
    /// <param name="senhaPlana">Senha escolhida pelo administrador.</param>
    public async Task RegistrarAdminInicial(UsuarioModel usuario, string senhaPlana)
    {
        if (await UsuarioJaExiste(usuario.Email))
        {
            Notificar("Este e-mail já está em uso.");
            return;
        }

        usuario.SenhaHash = CriptografarSenha(senhaPlana);

        await _usuarioRepository.Adicionar(usuario);
        await _usuarioRepository.SaveChanges();
    }

    /// <summary>
    /// Atualiza o perfil do administrador logado.
    /// </summary>
    /// <param name="usuarioId">ID do usuário administrador.</param>
    /// <param name="nome">Novo nome do usuário.</param>
    /// <param name="telefone">Novo telefone do usuário.</param>
    /// <param name="email">Novo e-mail do usuário.</param>
    /// <param name="senhaAtual">Senha atual do usuário.</param>
    /// <param name="novaSenha">Nova senha desejada pelo usuário (opcional).</param>
    /// <returns>O objeto Usuário atualizado ou null em caso de falha.</returns>
    public async Task<UsuarioModel?> AtualizarPerfil(Guid usuarioId, string nome, string telefone, string email, string senhaAtual, string? novaSenha)
    {
        var usuario = await _usuarioRepository.ObterPorId(usuarioId);

        if (usuario == null)
        {
            Notificar("Usuário não encontrado.");
            return null;
        }

        if (!ValidarSenhaAtual(usuario, senhaAtual))
        {
            Notificar("Senha atual incorreta.");
            return null;
        }

        if (!await ValidarEmailDisponivel(email, usuarioId))
        {
            Notificar("Este e-mail já está em uso por outro usuário.");
            return null;
        }

        usuario.Nome = nome;
        usuario.Telefone = telefone;
        usuario.Email = email;

        if (!string.IsNullOrWhiteSpace(novaSenha))
        {
            usuario.SenhaHash = CriptografarSenha(novaSenha);
        }

        await _usuarioRepository.Atualizar(usuario);
        await _usuarioRepository.SaveChanges();

        return usuario;
    }

    private bool ValidarSenhaAtual(UsuarioModel usuario, string senhaAtual)
    {
        return Argon2.Verify(usuario.SenhaHash, senhaAtual);
    }

    private async Task<bool> ValidarEmailDisponivel(string email, Guid usuarioIdAtual)
    {
        var usuarioExistente = await _usuarioRepository.ObterPorEmail(email);
        return usuarioExistente == null || usuarioExistente.Id == usuarioIdAtual;
    }

    private bool CredenciaisInvalidas(UsuarioModel usuario, string senha)
    {
        if (usuario == null) return true;
        return !Argon2.Verify(usuario.SenhaHash, senha);
    }

    private async Task GerarEConfigurarMfa(UsuarioModel usuario)
    {
        var codigo = GerarCodigoNumericoAleatorio();

        var mensagemEmail = GerarTemplateEmailMfa(codigo);
        await _emailService.EnviarEmail(usuario.Email, "[Pico do Horizonte] Código de Verificação", mensagemEmail);

        usuario.MfaCodigo = codigo;
        usuario.MfaExpiracao = DateTime.UtcNow.AddMinutes(5);

        await _usuarioRepository.Atualizar(usuario);
        await _usuarioRepository.SaveChanges();
    }

    private static string GerarTemplateEmailMfa(string codigo)
    {
        return $@"
            <!DOCTYPE html>
            <html lang=""pt-BR"">
            <head>
                <meta charset=""UTF-8"">
                <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                <title>Verifique sua identidade</title>
                <style>
                    body {{
                        font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Helvetica, Arial, sans-serif, 'Apple Color Emoji', 'Segoe UI Emoji';
                        line-height: 1.5;
                        color: #24292f;
                        background-color: #ffffff;
                        margin: 0;
                        padding: 0;
                    }}
                    .container {{
                        width: 100%;
                        max-width: 544px;
                        margin: 0 auto;
                        padding: 40px 20px;
                        text-align: center;
                    }}
                    .logo {{
                        margin-bottom: 24px;
                    }}
                    .logo h1 {{
                        font-size: 24px;
                        font-weight: 600;
                        margin: 0;
                        color: #24292f;
                    }}
                    .heading {{
                        font-size: 20px;
                        font-weight: 400;
                        margin-bottom: 16px;
                    }}
                    .code-box {{
                        font-family: ui-monospace, SFMono-Regular, 'SF Mono', Menlo, Consolas, 'Liberation Mono', monospace;
                        font-size: 36px;
                        font-weight: 600;
                        letter-spacing: 4px;
                        margin: 32px 0;
                        color: #24292f;
                    }}
                    .text-body {{
                        font-size: 14px;
                        text-align: left; /* O GitHub alinha o texto explicativo levemente à esquerda ou centro, mas o padrão email é left */
                        margin-bottom: 16px;
                    }}
                    .warning {{
                        font-size: 14px;
                        margin-top: 24px;
                        margin-bottom: 24px;
                        text-align: left;
                    }}
                    .footer {{
                        margin-top: 40px;
                        border-top: 1px solid #d0d7de;
                        padding-top: 24px;
                        font-size: 12px;
                        color: #57606a;
                        text-align: center;
                    }}
                    .footer p {{
                        margin: 4px 0;
                    }}
                </style>
            </head>
            <body>
                <div class=""container"">
                    <div class=""logo"">
                        <span style=""font-size: 32px;"">🏔️</span>
                    </div>

                    <div class=""heading"">
                        Por favor, verifique sua identidade
                    </div>

                    <div class=""text-body"" style=""text-align: center;"">
                        Aqui está o seu código de autenticação do Pico do Horizonte:
                    </div>

                    <div class=""code-box"">
                        {codigo}
                    </div>

                    <div class=""text-body"" style=""text-align: center;"">
                        Este código é válido por <strong>5 minutos</strong> e só pode ser usado uma vez.
                    </div>

                    <div class=""warning"" style=""text-align: center;"">
                        <strong>Não compartilhe este código com ninguém:</strong> nossa equipe nunca pedirá isso por telefone ou e-mail.
                    </div>

                    <div class=""text-body"" style=""text-align: center;"">
                        Obrigado,<br>
                        Equipe Pico do Horizonte
                    </div>

                    <div class=""footer"">
                        <p>Você está recebendo este e-mail porque uma verificação de código foi solicitada para sua conta.</p>
                        <p>Se não foi você, por favor ignore este e-mail.</p>
                        <p style=""margin-top: 16px;"">© {DateTime.UtcNow.Year} Pico do Horizonte</p>
                    </div>
                </div>
            </body>
            </html>";
    }

    private string GerarCodigoNumericoAleatorio()
    {
        return new Random().Next(100000, 999999).ToString();
    }

    private bool MfaInvalido(UsuarioModel usuario, string codigo)
    {
        return usuario == null || !usuario.ValidarMfa(codigo);
    }

    private async Task FinalizarLoginMfa(UsuarioModel usuario)
    {
        usuario.LimparMfa();
        await _usuarioRepository.Atualizar(usuario);
        await _usuarioRepository.SaveChanges();
    }

    private SecurityTokenDescriptor CriarDescriptorToken(UsuarioModel usuario)
    {
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Secret"]);
        var claims = GerarClaims(usuario);

        return new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"]
        };
    }

    private IEnumerable<Claim> GerarClaims(UsuarioModel usuario)
    {
        return new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Role, "Admin")
        };
    }

    private async Task<bool> UsuarioJaExiste(string email)
    {
        var usuarioExistente = await _usuarioRepository.ObterPorEmail(email);
        return usuarioExistente != null;
    }

    private string CriptografarSenha(string senhaPlana)
    {
        return Argon2.Hash(senhaPlana);
    }
}