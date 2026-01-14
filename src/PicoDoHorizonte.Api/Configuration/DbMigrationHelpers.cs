using Microsoft.EntityFrameworkCore;
using PicoDoHorizonte.Business.Auth.Interfaces;
using PicoDoHorizonte.Business.Usuario.Models;
using PicoDoHorizonte.Data.Context;

namespace PicoDoHorizonte.Api.Configuration;

/// <summary>
/// Classe auxiliar para gerenciamento de Migrations e Seed de dados.
/// </summary>
public static class DbMigrationHelpers
{
    /// <summary>
    /// Executa as migrations pendentes e cria o usuário administrador padrão se não existir.
    /// </summary>
    public static async Task EnsureSeedData(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        try
        {
            var context = services.GetRequiredService<PicoDoHorizonteDbContext>();
            var authService = services.GetRequiredService<IAuthService>();

            await context.Database.MigrateAsync();

            var adminUser = new UsuarioModel
            {
                Id = Guid.NewGuid(),
                Nome = "Admin",
                Email = "iagoalves.voador@gmail.com",
                Telefone = "31999999999"
            };

            await authService.RegistrarAdminInicial(adminUser, "112233");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao executar Seed de dados: {ex.Message}");
            throw;
        }
    }
}