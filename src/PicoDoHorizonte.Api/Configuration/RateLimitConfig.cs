using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace PicoDoHorizonte.Api.Configuration;

/// <summary>
/// Configurações de Rate Limiting para proteção da API.
/// </summary>
public static class RateLimitConfig
{
    public const string PolicyGlobal = "global";
    public const string PolicyPublica = "publica";
    public const string PolicyAdmin = "admin";
    public const string PolicyVisualizacao = "visualizacao";
    public const string PolicyAuth = "auth";

    /// <summary>
    /// Adiciona as políticas de Rate Limiting ao container de injeção de dependência.
    /// </summary>
    public static IServiceCollection AddRateLimitConfig(this IServiceCollection services, IConfiguration configuration)
    {
        var rateLimitSettings = configuration.GetSection("RateLimit").Get<RateLimitSettings>() ?? new RateLimitSettings();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.ContentType = "application/json";

                var retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfterValue)
                    ? retryAfterValue.TotalSeconds
                    : 60;

                context.HttpContext.Response.Headers.RetryAfter = retryAfter.ToString();

                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    errors = new[] { $"Limite de requisições excedido. Tente novamente em {retryAfter:F0} segundos." }
                }, cancellationToken);
            };

            // Política Global - Limite geral por IP
            options.AddPolicy(PolicyGlobal, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: GetClientIpAddress(httpContext),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = rateLimitSettings.Global.PermitLimit,
                        Window = TimeSpan.FromSeconds(rateLimitSettings.Global.WindowSeconds),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = rateLimitSettings.Global.QueueLimit
                    }));

            // Política Pública - Para endpoints de vitrine (mais permissiva)
            options.AddPolicy(PolicyPublica, httpContext =>
                RateLimitPartition.GetSlidingWindowLimiter(
                    partitionKey: GetClientIpAddress(httpContext),
                    factory: _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = rateLimitSettings.Publica.PermitLimit,
                        Window = TimeSpan.FromSeconds(rateLimitSettings.Publica.WindowSeconds),
                        SegmentsPerWindow = rateLimitSettings.Publica.SegmentsPerWindow,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = rateLimitSettings.Publica.QueueLimit
                    }));

            // Política Admin - Para endpoints administrativos (mais restritiva)
            options.AddPolicy(PolicyAdmin, httpContext =>
                RateLimitPartition.GetTokenBucketLimiter(
                    partitionKey: GetClientIpAddress(httpContext),
                    factory: _ => new TokenBucketRateLimiterOptions
                    {
                        TokenLimit = rateLimitSettings.Admin.TokenLimit,
                        TokensPerPeriod = rateLimitSettings.Admin.TokensPerPeriod,
                        ReplenishmentPeriod = TimeSpan.FromSeconds(rateLimitSettings.Admin.ReplenishmentPeriodSeconds),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = rateLimitSettings.Admin.QueueLimit
                    }));

            // Política Visualização - Para registrar views (evita spam de analytics)
            options.AddPolicy(PolicyVisualizacao, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: GetClientIpAddress(httpContext),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = rateLimitSettings.Visualizacao.PermitLimit,
                        Window = TimeSpan.FromSeconds(rateLimitSettings.Visualizacao.WindowSeconds),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    }));

            // Política Auth - Para endpoints de autenticação (muito restritiva - evita força bruta)
            options.AddPolicy(PolicyAuth, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: GetClientIpAddress(httpContext),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = rateLimitSettings.Auth.PermitLimit,
                        Window = TimeSpan.FromSeconds(rateLimitSettings.Auth.WindowSeconds),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    }));
        });

        return services;
    }

    /// <summary>
    /// Adiciona o middleware de Rate Limiting ao pipeline da aplicação.
    /// </summary>
    public static WebApplication UseRateLimitConfig(this WebApplication app)
    {
        app.UseRateLimiter();
        return app;
    }

    private static string GetClientIpAddress(HttpContext context)
    {
        // Verifica headers de proxy reverso (Nginx, Azure, etc.)
        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();

        if (!string.IsNullOrEmpty(forwardedFor))
        {
            // Pega o primeiro IP da lista (IP original do cliente)
            return forwardedFor.Split(',')[0].Trim();
        }

        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}

/// <summary>
/// Configurações de Rate Limiting carregadas do appsettings.json.
/// </summary>
public class RateLimitSettings
{
    public GlobalRateLimitSettings Global { get; set; } = new();
    public PublicaRateLimitSettings Publica { get; set; } = new();
    public AdminRateLimitSettings Admin { get; set; } = new();
    public VisualizacaoRateLimitSettings Visualizacao { get; set; } = new();
    public AuthRateLimitSettings Auth { get; set; } = new();
}

public class GlobalRateLimitSettings
{
    /// <summary>Número máximo de requisições por janela de tempo.</summary>
    public int PermitLimit { get; set; } = 100;

    /// <summary>Janela de tempo em segundos.</summary>
    public int WindowSeconds { get; set; } = 60;

    /// <summary>Número de requisições que podem aguardar na fila.</summary>
    public int QueueLimit { get; set; } = 10;
}

public class PublicaRateLimitSettings
{
    /// <summary>Número máximo de requisições por janela de tempo.</summary>
    public int PermitLimit { get; set; } = 60;

    /// <summary>Janela de tempo em segundos.</summary>
    public int WindowSeconds { get; set; } = 60;

    /// <summary>Número de segmentos da janela deslizante.</summary>
    public int SegmentsPerWindow { get; set; } = 6;

    /// <summary>Número de requisições que podem aguardar na fila.</summary>
    public int QueueLimit { get; set; } = 5;
}

public class AdminRateLimitSettings
{
    /// <summary>Número máximo de tokens no bucket.</summary>
    public int TokenLimit { get; set; } = 20;

    /// <summary>Tokens adicionados por período.</summary>
    public int TokensPerPeriod { get; set; } = 5;

    /// <summary>Período de reposição de tokens em segundos.</summary>
    public int ReplenishmentPeriodSeconds { get; set; } = 10;

    /// <summary>Número de requisições que podem aguardar na fila.</summary>
    public int QueueLimit { get; set; } = 2;
}

public class VisualizacaoRateLimitSettings
{
    /// <summary>Número máximo de visualizações por produto por janela.</summary>
    public int PermitLimit { get; set; } = 10;

    /// <summary>Janela de tempo em segundos.</summary>
    public int WindowSeconds { get; set; } = 60;
}

public class AuthRateLimitSettings
{
    /// <summary>Número máximo de tentativas de login por janela.</summary>
    public int PermitLimit { get; set; } = 5;

    /// <summary>Janela de tempo em segundos (5 minutos por padrão).</summary>
    public int WindowSeconds { get; set; } = 300;
}
