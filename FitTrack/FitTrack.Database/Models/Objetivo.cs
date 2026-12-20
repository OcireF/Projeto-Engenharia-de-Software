using FitTrack.Database.Models.Utilizadores;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FitTrack.Database.Models.Templates
{
    public enum TipoPrazo { Diario, Semanal, Mensal } //R25 prazo
    public sealed class Objetivo
    {
        [Key]
        public int Id { get; set; }
        public int ClienteId { get; set; }

        [Required, StringLength(50, MinimumLength = 5)]   // R25 5 a 50 carateres
        public required string Nome { get; set; }

        [StringLength(250)]                             // R25: resumo opcional
        public string? Resumo { get; set; }

        public required string TipoWorkout { get; set; }   // R25
        public TipoPrazo TipoPrazo { get; set; }        // R25

        [Range(1, int.MaxValue)]
        public int Meta { get; set; }   // R25: número de workouts

        // R25 (parcial): os limites existem no modelo, mas não há criação/modificação/remoção via backend.
        // R26 (não implementado): falta calcular progresso automático a partir do histórico e prazo.

        public Cliente Cliente { get; set; } = null!;
    }
}
