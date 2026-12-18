using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories;

namespace FitTrack.Server.Services
{
    public class InscricoesService(InscricoesRepository IncRep)
    {
        public bool CreateInscricao(int clienteId, int ptId)
        {
            // R20: um cliente só pode estar inscrito num PT de cada vez
            var atual = IncRep.GetInscricaoAtualDoCliente(clienteId);
            if (atual != null)
                throw new InvalidOperationException("O cliente já tem uma inscrição pendente ou ativa");

            Inscricao Inscricao = new Inscricao
            {
                ClienteId = clienteId,
                PersonalTrainerId = ptId
            };
            var results = IncRep.Add(Inscricao);
            //TODO: email pt
            return results;
        }

        public void AceitarInscricao(int inscricaoId, int ptId)
        {
            var inscricao = IncRep.Get(inscricaoId);
            if (inscricao == null || inscricao.PersonalTrainerId != ptId || inscricao.Estado != EstadoInscricao.Pendente)
                throw new InvalidOperationException("Pedido inválido");

            inscricao.Estado = EstadoInscricao.Ativa;
            IncRep.Update(inscricao);
        }

        public void CancelarInscricao(int clienteId)
        {
            var inscricao = IncRep.GetInscricaoAtualDoCliente(clienteId);
            if (inscricao == null) throw new InvalidOperationException("Sem inscrição");

            inscricao.Estado = EstadoInscricao.Cancelada; // R23: o PT perde acesso, o histórico mantém-se
            IncRep.Update(inscricao);
        }
    }
}
