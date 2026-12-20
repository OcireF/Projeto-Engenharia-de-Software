using FitTrack.Database.Models.Utilizadores;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FitTrack.Database.Models
{
    // R19: só é criada quando o cliente marca o workout como completo
    public sealed class ExecucaoWorkout
    {
        [Key]
        public int Id { get; set; }
        public int ClienteId { get; set; }   // R27: histórico pessoal
        public int? WorkoutId { get; set; } // R17: pode ficar nulo se o workout for removido
        public DateOnly DataRealizado { get; set; }
        public string NomeWorkout { get; set; } = "";   // R17: cópia do nome para não ser apagada com workout

        //Associados
        public Cliente Cliente { get; set; } = null!;
        public Workout? Workout { get; set; }
    }
}
