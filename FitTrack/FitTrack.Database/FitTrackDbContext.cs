using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Database;

public sealed class FitTrackDbContext : IdentityDbContext<Utilizador, IdentityRole<int>, int>
{
    public FitTrackDbContext(DbContextOptions<FitTrackDbContext> options)
        : base(options)
    {
    }

    public DbSet<Exercicio> Exercicios => Set<Exercicio>();
}
