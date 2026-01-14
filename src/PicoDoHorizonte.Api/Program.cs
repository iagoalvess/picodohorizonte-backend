using Microsoft.EntityFrameworkCore;
using PicoDoHorizonte.Api.Configuration;
using PicoDoHorizonte.Data.Context;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuração do Banco de Dados
builder.Services.AddDbContext<PicoDoHorizonteDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// 2. Configurações de API (WebAPI, Versionamento, CORS)
builder.Services.AddApiConfig(builder.Configuration);

// 3. Configuração do Rate Limiting
builder.Services.AddRateLimitConfig(builder.Configuration);

// 4. Configuração do Swagger
builder.Services.AddSwaggerConfig();

// 5. Injeção de Dependência (Nossas classes)
builder.Services.ResolveDependencies();

var app = builder.Build();

// 5. Pipeline de Configuração (Middlewares)
app.UseApiConfig(app.Environment);

app.UseSwaggerConfig();

await DbMigrationHelpers.EnsureSeedData(app);

app.Run();