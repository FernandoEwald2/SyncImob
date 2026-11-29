using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using backend;
using backend.Integracoes.Meta;
using backend.Models;
using backend.Integracoes.Olx;
using backend.Middlewares;
using backend.Repositories;
using backend.Services;
using backend.Workers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Banco de dados (PostgreSQL, colunas em snake_case)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
           .UseSnakeCaseNamingConvention());


// Repositórios
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IPerfilRepository, PerfilRepository>();
builder.Services.AddScoped<IImovelRepository, ImovelRepository>();
builder.Services.AddScoped<IConfiguracaoRepository, ConfiguracaoRepository>();
builder.Services.AddScoped<ISincronizacaoLogRepository, SincronizacaoLogRepository>();

// Serviços
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
builder.Services.AddSingleton<SincronizacaoLock>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRecuperacaoSenhaService, RecuperacaoSenhaService>();
builder.Services.AddSingleton(EmailSettings.Ler(builder.Configuration));
builder.Services.AddSingleton<IEnvioEmail, EnvioEmailSmtp>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddSingleton(UsuarioPrincipal.Ler(builder.Configuration));
builder.Services.AddScoped<IPerfilService, PerfilService>();
builder.Services.AddScoped<IImovelService, ImovelService>();
builder.Services.AddScoped<IConfiguracaoService, ConfiguracaoService>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();
builder.Services.AddScoped<ISincronizacaoService, SincronizacaoService>();

// Integrações externas
builder.Services.AddScoped<IOlxService, OlxService>();
builder.Services.AddScoped<IMetaCatalogoClient, MetaCatalogoClient>();
builder.Services.AddHttpClient(OlxService.NomeHttpClient, client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.UserAgent.ParseAdd(
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0 Safari/537.36");
    client.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
    client.DefaultRequestHeaders.AcceptLanguage.ParseAdd("pt-BR,pt;q=0.9");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    AutomaticDecompression = DecompressionMethods.All
});
builder.Services.AddHttpClient(MetaCatalogoClient.NomeHttpClient, client => client.Timeout = TimeSpan.FromSeconds(60));

// Sincronização automática em segundo plano
builder.Services.AddHostedService<SincronizacaoAutomaticaWorker>();

// Autenticação JWT
var jwtSecret = JwtTokenService.ObterSecret(builder.Configuration);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = JwtTokenService.JwtIssuer,
            ValidAudience = JwtTokenService.JwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            // O padrão aceita o token 5 min depois de vencido; com sessão de 15 min isso pesa demais
            ClockSkew = TimeSpan.FromSeconds(30)
        };
        // Token válido na assinatura, mas o usuário foi desativado ou teve a senha redefinida depois de emitido: recusa.
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var principal = context.Principal!;
                if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
                {
                    context.Fail("Token sem usuário.");
                    return;
                }

                _ = int.TryParse(principal.FindFirstValue(JwtTokenService.ClaimVersaoSessao), out var versaoDoToken);
                var repositorio = context.HttpContext.RequestServices.GetRequiredService<IUsuarioRepository>();
                if (await repositorio.ObterVersaoSessaoAsync(usuarioId) != versaoDoToken)
                    context.Fail("Sessão encerrada.");
            }
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SyncImob - Canal Pro → Catálogo do WhatsApp", Version = "v1" });
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "backend.xml"));
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

await InicializarBancoAsync(app);

app.UseMiddleware<TratamentoErrosMiddleware>();

if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("SWAGGER_ENABLED"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();

app.Run();

// Aplica as migrations e cria o usuário administrador na primeira execução.
// Tenta algumas vezes porque, no Docker, o Postgres pode demorar a subir.
static async Task InicializarBancoAsync(WebApplication app)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();

    for (var tentativa = 1; ; tentativa++)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.MigrateAsync();

            var login = app.Configuration["ADMIN_LOGIN"] ?? "admin";
            var senha = app.Configuration["ADMIN_SENHA"];
            if (string.IsNullOrWhiteSpace(senha))
            {
                senha = "admin123";
                logger.LogWarning("ADMIN_SENHA não definida: usando senha padrão 'admin123' para o primeiro usuário. Troque-a no painel.");
            }

            // Só redefine com uma ADMIN_SENHA de verdade no .env (nunca com a senha padrão)
            var redefinir = app.Configuration.GetValue<bool>("ADMIN_REDEFINIR_SENHA") && !string.IsNullOrWhiteSpace(app.Configuration["ADMIN_SENHA"]);
            var alterou = await scope.ServiceProvider.GetRequiredService<IAuthService>().GarantirUsuarioInicialAsync(login, senha, redefinir);
            if (redefinir && alterou)
                logger.LogWarning("Senha do usuário '{Login}' redefinida pela ADMIN_SENHA. Volte ADMIN_REDEFINIR_SENHA para false no .env.", login);
            return;
        }
        catch (Exception ex) when (tentativa < 10)
        {
            logger.LogWarning("Banco indisponível (tentativa {Tentativa}/10): {Mensagem}", tentativa, ex.Message);
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }
}

public partial class Program { }
