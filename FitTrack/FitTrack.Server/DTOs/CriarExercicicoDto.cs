using FitTrack.Database.Models;
using System.ComponentModel.DataAnnotations;

namespace FitTrack.Server.DTOs
{
    public record CriarExercicioDto(
        [Required, StringLength(25, MinimumLength = 3)] string Nome,
        [StringLength(50)] string? Descricao,
        GrupoMuscular GrupoMuscular,
        [Required, StringLength(100, MinimumLength = 10)] string Instrucoes,
        string? ImagemPath   // R11.1 (não implementado): falta validar tipo JPG/PNG e tamanho máximo de 2 MB
    );
}
