using FitTrack.Database.Models.Utilizadores;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrack.Database.Models
{
    [Index(nameof(WorkoutId), nameof(Ordem), IsUnique = true)] //R14 valor da ordem unico para um workout
    public sealed class ExercicioWorkout
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Workout))]
        public int WorkoutId { get; set; }
            public Workout Workout { get; set; } = null!;

        [ForeignKey(nameof(Exercicio))]
        public int ExercicioId { get; set; }
            public Exercicio Exercicio { get; set; } = null!;

        [Range(1, 20)]                         // R14: máximo 20 exercícios num workout
        public int Ordem { get; set; }

        [Range(1, 10)]                         // R14.1 1 a 10 series
        public int Series { get; set; }

        [Range(1, 100)]                        // R14.1 1 a 100 repeticoes
        // R14.1 (parcial): séries/repetições têm validação; falta garantir exclusivamente repetições OU duração em todas as operações.
        public int? Repeticoes { get; set; }

        [Range(1, int.MaxValue)]
        public int? DuracaoSegundos { get; set; }
    }
}
