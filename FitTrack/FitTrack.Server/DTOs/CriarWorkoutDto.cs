using System.ComponentModel.DataAnnotations;

namespace FitTrack.Server.DTOs
{
    public class ExercicioWorkoutDto // R14
    {
        public int ExercicioId { get; set; }
        [Range(1, 20)] public int Ordem { get; set; }
        [Range(1, 10)] public int Series { get; set; }
        [Range(1, 100)] public int? Repeticoes { get; set; }
        [Range(1, 7200)] public int? DuracaoSegundos { get; set; }   // R14.1: repetições OU duração
    }

    public class CriarWorkoutDto
    {
        [Required, StringLength(50, MinimumLength = 3)] public string Nome { get; set; } = "";
        [StringLength(250)] public string Descricao { get; set; } = "";
        [Required] public string Categoria { get; set; } = "";       // valida contra a lista fixa
        public bool Publico { get; set; } = false;                   // R15: privado por omissão
        [MinLength(1), MaxLength(20)]
        public List<ExercicioWorkoutDto> Exercicios { get; set; } = new();   // R14
    }
}
