using FitTrack.Database.Models.Utilizadores;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FitTrack.Database.Models
{
    public sealed class Workout
    {
        public int Id { get; set; }
        [ForeignKey(nameof(Utilizador))]
        public int PesonalTrainerId { get; set; }
        public string Name { get; set; } = "";
        public string Descricao { get; set; } = "";
        public string Categoria { get; set; } = "";
        public bool Publico { get; set; }
        public bool Ativo { get; set; }
    }
}
