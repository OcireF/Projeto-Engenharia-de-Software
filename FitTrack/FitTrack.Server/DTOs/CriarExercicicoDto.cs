using FitTrack.Database.Models;
using System.ComponentModel.DataAnnotations;

namespace FitTrack.Server.DTOs
{
    public record CriarExercicioDto(
        [Required, StringLength(25, MinimumLength = 3)] string Nome,
        [StringLength(50)] string? Descricao,
        GrupoMuscular GrupoMuscular,
        [Required, StringLength(100, MinimumLength = 10)] string Instrucoes,
        string? ImagemPath   // TODO: this sould send a image and the value saved be the path
    );
}
