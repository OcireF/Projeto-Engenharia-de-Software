using FitTrack.Database.Models.Templates;
using System;
using System.Collections.Generic;
using System.Text;

namespace FitTrack.Database.Models.Utilizadores
{
    public sealed class Cliente : Utilizador
    {
        public List<Objetivo> Objetivos { get; set; } = [];
        public List<ExecucaoWorkout> Execucoes { get; set; } = [];
        public Inscricao? Inscricoes { get; set; } //Inscrição ativa/espera
        public List<Inscricao> InscricoesExpiradas { get; set; } = [];
    }
}
