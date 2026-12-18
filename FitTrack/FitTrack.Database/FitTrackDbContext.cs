using FitTrack.Database.Models;
using FitTrack.Database.Models.Templates;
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
    //public DbSet<Utilizador> Utilizadores => Set<Utilizador>();
    //PersonalTrainers
    public DbSet<PersonalTrainer> PersonalTrainers => Set<PersonalTrainer>();
    public DbSet<Exercicio> Exercicios => Set<Exercicio>();
    public DbSet<ExercicioWorkout> ExercicioWorkouts => Set<ExercicioWorkout>();
    public DbSet<Workout> Workouts => Set<Workout>();

    //Clientes
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<ExecucaoWorkout> ExecucaoWorkouts => Set<ExecucaoWorkout>();
    public DbSet<Objetivo> Objetivos => Set<Objetivo>();

    //entre Clientes e PersonalTrainers
    public DbSet<Inscricao> Inscricoes => Set<Inscricao>();
    
    //Gestor
    public DbSet<GestorSistema> GestoresSistema => Set<GestorSistema>();
}
