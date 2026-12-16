using FitTrack.Database;
using FitTrack.Database.Models.Utilizadores;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapGroup("/api/auth").MapIdentityApi<Utilizador>();
app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
