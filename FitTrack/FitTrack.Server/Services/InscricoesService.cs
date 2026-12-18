using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Server.Services
{
    public class InscricoesService(InscricoesRepository IncRep)
    {
        public async Task CreateInscricao(int clienteId, int ptId)
        {
            // R20: um cliente só pode estar inscrito num PT de cada vez
            var atual = await IncRep.GetInscricaoAtualDoCliente(clienteId);
            if (atual != null)
                throw new InvalidOperationException("O cliente já tem uma inscrição pendente ou ativa");

            var ptAtivo = await IncRep.IsPersonalTrainerAtive(ptId);
            if(!ptAtivo)
                throw new InvalidOperationException("O PT não existe ou não está ativo");

            Inscricao inscricao = new Inscricao
            {
                ClienteId = clienteId,
                PersonalTrainerId = ptId
            };
            await IncRep.AddAsync(inscricao);
            //TODO: email pt
        }


        public async Task AceitarInscricao(int inscricaoId, int ptId)
        {
            var inscricao = await IncRep.GetByIdAsync(inscricaoId);
            if (inscricao == null || inscricao.PersonalTrainerId != ptId || inscricao.Estado != EstadoInscricao.Pendente)
                throw new InvalidOperationException("Pedido inválido");

            if (inscricao.DataPedido < DateTime.UtcNow.AddHours(-24))
                throw new InvalidOperationException("O pedido expirou");

            inscricao.Estado = EstadoInscricao.Ativa;
            await IncRep.Update(inscricao);
        }

        public async Task RecusarInscricao(int inscricaoId, int ptId)
        {
            var inscricao = await IncRep.GetByIdAsync(inscricaoId);
            if (inscricao == null || inscricao.PersonalTrainerId != ptId || inscricao.Estado != EstadoInscricao.Pendente)
                throw new InvalidOperationException("Pedido inválido");

            inscricao.Estado = EstadoInscricao.Recusada;
            await IncRep.Update(inscricao);
        }

        public async Task CancelarInscricao(int clienteId)
        {
            var inscricao = await IncRep.GetInscricaoAtualDoCliente(clienteId);
            if (inscricao == null) throw new InvalidOperationException("Sem inscrição");

            inscricao.Estado = EstadoInscricao.Cancelada; // R23: o PT perde acesso, o histórico mantém-se
            await IncRep.Update(inscricao);
        }
    }
}
