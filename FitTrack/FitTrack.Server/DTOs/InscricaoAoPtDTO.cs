using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;

namespace FitTrack.Server.DTOs
{
    public class InscricaoAoPtDTO
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public String Estado { get; set; } = "";
        public DateTime DataPedido { get; set; } = DateTime.UtcNow;

        public InscricaoAoPtDTO(Inscricao inscricao)
        {
            Id = inscricao.Id;
            ClienteId = inscricao.ClienteId;
            Estado = inscricao.Estado.ToString();
            DataPedido = inscricao.DataPedido;
        }
    }
}
