using FitTrack.Database.Models.Templates;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FitTrack.Database.Models.Utilizadores
{
    public sealed class Cliente : Utilizador
    {
        public List<Objetivo> Objetivos { get; set; } = [];
        public List<ExecucaoWorkout> Execucoes { get; set; } = [];
        /*public Inscricao? Inscricoes { get; set; } //Inscrição ativa/espera
        public List<Inscricao> InscricoesExpiradas { get; set; } = [];*/

        public List<Inscricao> Inscricoes { get; set; } = [];   // todas, de qualquer estado

        // Conveniência, não é coluna da BD
        [NotMapped]
        public Inscricao? InscricaoAtual =>
            Inscricoes.FirstOrDefault(i =>
                i.Estado == EstadoInscricao.Pendente || i.Estado == EstadoInscricao.Ativa);
    }
}
