using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;

namespace FitTrack.Server.DTOs
{
    public class InscricaoClienteDTO
    {
        public int Id { get; set; }
        public int PersonalTrainerId { get; set; }
        public String Estado { get; set; } = "";
        public DateTime DataPedido { get; set; } = DateTime.UtcNow;

        public InscricaoClienteDTO(Inscricao inscricao)
        {
            Id = inscricao.Id;
            PersonalTrainerId = inscricao.PersonalTrainerId;
            Estado = inscricao.Estado.ToString();
            DataPedido = inscricao.DataPedido;
        }
    }
}
