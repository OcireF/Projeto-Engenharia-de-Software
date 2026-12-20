using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories;
using FitTrack.Server.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Server.Services
{
    public class InscricoesService(InscricoesRepository IncRep, PersonalTrainersRepository PtRep)
    {
        public async Task<List<PersonalTrainerDto>> GetPersonalTrainersAtivos()
        {
            return (await PtRep.GetALL())
                    .Where(pt => pt.State == AccountState.ativada)
                    .Select(u => new PersonalTrainerDto(u.Id, u.Email))
                    .ToList();
        }

        public async Task CreateInscricao(int clienteId, int ptId)
        {
            // R20: um cliente só pode estar inscrito num PT de cada vez
            var atual = await IncRep.GetInscricaoAtualDoCliente(clienteId);
            if (atual != null)
                throw new InvalidOperationException("O cliente já tem uma inscrição pendente ou ativa");

            var ptAtivo = await PtRep.IsPersonalTrainerAtive(ptId);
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

        public async Task CancelarInscricao(int clienteId)
        {
            var inscricao = await GetInscricaoAtual(clienteId); //IncRep.GetInscricaoAtualDoCliente(clienteId);
            //if (inscricao == null) throw new InvalidOperationException("Sem inscrição");

            inscricao.Estado = EstadoInscricao.Cancelada; // R23: o PT perde acesso, o histórico mantém-se
            await IncRep.Update(inscricao);
        }

        public async Task<Inscricao> GetInscricaoAtual(int clienteId)
        {
            var inscricao = await IncRep.GetInscricaoAtualDoCliente(clienteId);
            if (inscricao == null) throw new InvalidOperationException("Sem inscrição");

            return inscricao;
        }


        //Personal Trainer Services
        public async Task<List<Inscricao>> GetPendentesPt(int ptId)
        {
            return await IncRep.GetPendentesDoPtAsync(ptId);
        }
        public async Task<List<Inscricao>> GetAtivasPt(int ptId)
        {
            return await IncRep.GetAtivasDoPtAsync(ptId);
        }
        // R21 (parcial): existe estado Pendente e não dá acesso ao PT até aceitar; falta enviar notificação por mail.
        // R21.1 (parcial): aceitar rejeita pedidos com mais de 24 horas, mas não expira pedidos automaticamente nem persiste Expirada.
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
    }
}
