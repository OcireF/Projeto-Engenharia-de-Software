using FitTrack.Database.Models;
using FitTrack.Database.Models.Templates;
using FitTrack.Database.Models.Utilizadores;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Database;

public sealed class FitTrackDbContext : IdentityDbContext<Utilizador, IdentityRole<int>, int>
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // R17: preservar histórico de execuções quando um Workout é eliminado
        modelBuilder.Entity<ExecucaoWorkout>()
            .HasOne(e => e.Workout)
            .WithMany()
            .HasForeignKey(e => e.WorkoutId)
            .OnDelete(DeleteBehavior.SetNull);
    }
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
    
    // R9: não existe validação/backend de gestão de gestores.
    // R24: não existe término automático das inscrições nem notificação por mail ao desativar/remover PT.
    // R28/R28.1/R29/R29.1: não existem entidades ou consultas/endpoints para painel, período ou auditoria do Gestor.
    //Gestor
    public DbSet<GestorSistema> GestoresSistema => Set<GestorSistema>();
}
