using FitTrack.Database.Models;

namespace FitTrack.Server.DTOs
{
    public class WorkoutDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string? Descricao { get; set; }
        public string Categoria { get; set; } = "";
        public bool Publico { get; set; }
        public List<ExercicioWorkoutDetalheDto> Exercicios { get; set; } = new();

        public WorkoutDto() { }

        public WorkoutDto(Workout w)
        {
            Id = w.Id;
            Nome = w.Nome;
            Descricao = w.Descricao;
            Categoria = w.Categoria.ToString();
            Publico = w.Publico;
            Exercicios = w.Exercicios                      // ajusta ao nome da tua navegação
                .OrderBy(e => e.Ordem)
                .Select(e => new ExercicioWorkoutDetalheDto(e))
                .ToList();
        }
    }

    public class ExercicioWorkoutDetalheDto
    {
        public int ExercicioId { get; set; }
        public string NomeExercicio { get; set; } = "";
        public string GrupoMuscular { get; set; } = "";
        public int Ordem { get; set; }
        public int Series { get; set; }
        public int? Repeticoes { get; set; }
        public int? DuracaoSegundos { get; set; }

        public ExercicioWorkoutDetalheDto() { }

        public ExercicioWorkoutDetalheDto(ExercicioWorkout ew)
        {
            ExercicioId = ew.ExercicioId;
            NomeExercicio = ew.Exercicio.Nome;            // exige Include(Exercicio)
            GrupoMuscular = ew.Exercicio.GrupoMuscular.ToString();
            Ordem = ew.Ordem;
            Series = ew.Series;
            Repeticoes = ew.Repeticoes;
            DuracaoSegundos = ew.DuracaoSegundos;
        }
    }
}
