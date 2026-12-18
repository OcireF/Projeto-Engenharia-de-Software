using FitTrack.Database.Models.Utilizadores;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FitTrack.Database.Models
{
    public enum EstadoInscricao { Pendente, Ativa, Recusada, Expirada, Cancelada }
    public sealed class Inscricao
    {
        [Key]
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int PersonalTrainerId { get; set; }
        public EstadoInscricao Estado { get; set; } = EstadoInscricao.Pendente;  // R21 estado inicial da Inscricao é Pendente
        public DateTime DataPedido { get; set; } = DateTime.UtcNow;              // R21.1 expira em 24 horas, por isso é necessario guardar a data do pedido

        public Cliente Cliente { get; set; } = null!; //can not be null, so we use null! to suppress the warning
        public PersonalTrainer PersonalTrainer { get; set; } = null!;
    }
}
