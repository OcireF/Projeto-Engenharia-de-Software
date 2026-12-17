using System;
using System.Collections.Generic;
using System.Text;

namespace FitTrack.Database.Models.Utilizadores
{
    public sealed class PersonalTrainer : Utilizador
    {
        public List<Exercicio> Exercicios { get; set; } = [];
        public List<Workout> Workouts { get; set; } = [];
        //public List<Inscricao> Inscricoes { get; set; } = [];
    }
}
