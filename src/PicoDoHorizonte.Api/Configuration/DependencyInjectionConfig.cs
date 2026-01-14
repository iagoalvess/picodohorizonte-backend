using PicoDoHorizonte.Api.Extensions;
using PicoDoHorizonte.Api.Services;
using PicoDoHorizonte.Business.AuditLog.Interfaces;
using PicoDoHorizonte.Business.Auth.Interfaces;
using PicoDoHorizonte.Business.Categoria.Interfaces;
using PicoDoHorizonte.Business.Categoria.Services;
using PicoDoHorizonte.Business.Email.Interfaces;
using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Notificacao;
using PicoDoHorizonte.Business.Notificacao.Interfaces;
using PicoDoHorizonte.Business.Produto.Interfaces;
using PicoDoHorizonte.Business.Produto.Services;
using PicoDoHorizonte.Business.Services;
using PicoDoHorizonte.Business.Usuario.Interfaces;
using PicoDoHorizonte.Data.Categoria.Repository;
using PicoDoHorizonte.Data.Context;
using PicoDoHorizonte.Data.Repository;
using PicoDoHorizonte.Data.Repository.AuditLog;
using PicoDoHorizonte.Data.Repository.Produto;
using PicoDoHorizonte.Data.Usuario.Repository;

namespace PicoDoHorizonte.Api.Configuration;

/// <summary>
/// Configuração centralizada da Injeção de Dependência (IoC).
/// </summary>
public static class DependencyInjectionConfig
{
    /// <summary>
    /// Registra todas as dependências do sistema.
    /// </summary>
    public static IServiceCollection ResolveDependencies(this IServiceCollection services)
    {
        services.AddScoped<PicoDoHorizonteDbContext>();
        services.AddScoped<INotificador, Notificador>();
        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddScoped<IUser, AspNetUser>();

        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<ICategoriaService, CategoriaService>();

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailService, EmailService>();

        services.AddScoped<IProdutoRepository, ProdutoRepository>();
        services.AddScoped<IProdutoService, ProdutoService>();
        services.AddScoped<IImagemProdutoRepository, ImagemProdutoRepository>();

        services.AddScoped<IUploadService, AzureBlobStorageService>();
        services.AddScoped<IAuditRepository, AuditRepository>();

        services.AddScoped<IProdutoAnalyticsRepository, ProdutoAnalyticsRepository>();

        return services;
    }
}