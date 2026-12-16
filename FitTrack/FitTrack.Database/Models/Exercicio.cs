using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrack.Database.Models
{
    public sealed class Exercicio
    {
        public int Id { get; set; }
        [ForeignKey(nameof(Utilizador))]
        public int PesonalTrainerId { get; set; }
        public string Name { get; set; } = "";
        public string Descricao { get; set; } = "";
        public string GrupoMuscular { get; set; } = "";
        public string Instrucoes { get; set; } = "";
        public string ImagemPath { get; set; } = ""; //path
        public bool Ativo { get; set; }

        public Utilizador Utilizador { get; set; } = null!; //o utilizador de ForeignKey
    }
}
