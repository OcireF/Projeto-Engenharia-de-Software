using FitTrack.Database;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories;
using FitTrack.Server;
using FitTrack.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("FitTrack");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'FitTrack' is not configured. Set it using ConnectionStrings__FitTrack.");
}

builder.Services.AddDbContext<FitTrackDbContext>(options =>
    options.UseNpgsql(connectionString));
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
app.UseAuthorization();

app.MapGroup("/api/auth").MapIdentityApi<Utilizador>();
app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
