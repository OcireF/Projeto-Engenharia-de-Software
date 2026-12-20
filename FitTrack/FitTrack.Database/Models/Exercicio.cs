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

    [Index(nameof(PersonalTrainerId), nameof(Nome), IsUnique = true)] //R11 nome unico para o PersonalTrainer
    public sealed class Exercicio
    {
        [Key]
        public int Id { get; set; } //key primaria (automatico sem Index)
        [ForeignKey(nameof(PersonalTrainer))]
        public int PersonalTrainerId { get; set; }                   // R13 pessoal ao PersonalTrainer

        [Required, StringLength(25, MinimumLength = 3)]              // R11 entre 3 a 25
        public string Nome { get; set; } = "";

        [StringLength(50)]                                           // R11: 0 a 50 caracters
        public string? Descricao { get; set; }

        public GrupoMuscular GrupoMuscular { get; set; }             // R11: lista fixa

        [Required, StringLength(100, MinimumLength = 10)]            // R11: 10 a 100 caracters
        public string Instrucoes { get; set; } = "";

        public string? ImagemPath { get; set; }                      // R11.1 (não implementado): falta validar JPG/PNG e tamanho máximo de 2 MB

        public bool Ativo { get; set; } = true;

        //associados
        public PersonalTrainer PersonalTrainer { get; set; } = null!;
    }
}
