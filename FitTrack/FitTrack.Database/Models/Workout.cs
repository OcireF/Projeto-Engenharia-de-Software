using FitTrack.Database.Models.Utilizadores;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrack.Database.Models
{
    public enum CategoriaWorkout
    {
        Forca, Cardio, Mobilidade, CorpoInteiro
    }

    public sealed class Workout
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(PersonalTrainer))]
        public int PersonalTrainerId { get; set; }          // R16 Personal Trainer autor

        [Required, StringLength(50)]                        // R14 (em falta nos requesitos o limite defenido 50)
        public string Nome { get; set; } = "";

        [Required, StringLength(250)]                       // R14 (em falta nos requesitos o limite defenido 250)
        public string Descricao { get; set; } = "";

        public CategoriaWorkout Categoria { get; set; }     // R14: lista fixa

        public bool Publico { get; set; }                   // R15: privado por omissão
        public bool Ativo { get; set; } = true;             // false = removido

        public PersonalTrainer PersonalTrainer { get; set; } = null!;

        public List<ExercicioWorkout> Exercicios { get; set; } = []; // R14
    }
}
