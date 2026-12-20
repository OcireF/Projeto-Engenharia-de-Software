using FitTrack.Database;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories;
using FitTrack.Server;
using FitTrack.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// R4: HTTPS/TLS configurado com UseHttpsRedirection; depende da configuração HTTPS do servidor em produção.
var connectionString = builder.Configuration.GetConnectionString("FitTrack");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'FitTrack' is not configured. Set it using ConnectionStrings__FitTrack.");
}

builder.Services.AddDbContext<FitTrackDbContext>(options =>
    options.UseNpgsql(connectionString));
// R1 (parcial): ASP.NET Identity valida e normaliza emails, mas o formulário também deve impor formato válido.
// R2/R3: ASP.NET Identity aplica política de password e guarda PasswordHash com salt; não foram alterados na aplicação.
// R6/R7 (não implementados): falta bloquear uma conta desativada e configurar 3 tentativas/15 minutos.
builder.Services.AddIdentityApiEndpoints<Utilizador>()
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<FitTrackDbContext>();
builder.Services.AddAuthorization();

builder.Services
    .AddScoped<ClientesRepository>()
    .AddScoped<ExercicioRepository>()
    .AddScoped<InscricoesRepository>()
    .AddScoped<PersonalTrainersRepository>()
    .AddScoped<WorkoutRepository>()
    .AddScoped<HistoricoRepository>();

builder.Services
    .AddScoped<InscricoesService>()
    .AddScoped<GerirCatalogoService>()
    .AddScoped<HistoricoService>();


builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            ["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer"
            }
        };

        document.Security =
        [
            new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            }
        ];

        return Task.CompletedTask;
    });
});

//EXECTUTION
var app = builder.Build();

// Seed (só em desenvolvimento)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var sp = scope.ServiceProvider;

    var db = sp.GetRequiredService<FitTrackDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db, sp.GetRequiredService<IPasswordHasher<Utilizador>>());
}

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "FitTrack v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization(); // R5: os controladores limitam o acesso por roles; o redirecionamento funcional é feito no cliente.

app.MapGroup("/api/auth").MapIdentityApi<Utilizador>();
app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
