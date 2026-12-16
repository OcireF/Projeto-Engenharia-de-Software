using FitTrack.Database.Models.Utilizadores;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrack.Database.Models
{
    public enum GrupoMuscular //enum dos tipos de Exercicios
    {
        Peito, Costas, Ombros, Bicipites, Tricipites, Pernas, Gluteos, Abdominais
    }

    [Index(nameof(PersonalTrainerId), nameof(Nome), IsUnique = true)] //nome unico para o PersonalTrainer
    public sealed class Exercicio
    {
        public int Id { get; set; } //key primaria (automatico sem Index)
        public int PersonalTrainerId { get; set; }                   // R13 pessoal ao PersonalTrainer
        public PersonalTrainer PersonalTrainer { get; set; } = null!;

        [Required, StringLength(25, MinimumLength = 3)]              // R11
        public string Nome { get; set; } = "";

        [StringLength(50)]                                           // R11: 0 a 50
        public string? Descricao { get; set; }

        public GrupoMuscular GrupoMuscular { get; set; }             // R11: lista fixa

        [Required, StringLength(100, MinimumLength = 10)]            // R11
        public string Instrucoes { get; set; } = "";

        public string? ImagemPath { get; set; }                      // R11.1: opcional

        public bool Ativo { get; set; } = true;

        /*
        public int Id { get; set; }
        [ForeignKey(nameof(PersonalTrainer))]
        public int PesonalTrainerId { get; set; }
        public string Nome { get; set; } = "";
        public string Descricao { get; set; } = "";
        public string GrupoMuscular { get; set; } = "";
        public string Instrucoes { get; set; } = "";
        public string ImagemPath { get; set; } = ""; //path
        public bool Ativo { get; set; }

        public PersonalTrainer PersonalTrainer { get; set; } = null!; //o utilizador de ForeignKey*/
    }
}
