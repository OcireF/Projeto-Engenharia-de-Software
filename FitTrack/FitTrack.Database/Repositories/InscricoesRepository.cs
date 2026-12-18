using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FitTrack.Database.Repositories
{
    public class InscricoesRepository(FitTrackDbContext db) : RepositoryBase<Inscricao>(db)
    {
        protected override DbSet<Inscricao> DataBase => _db.Inscricoes;
        //protected DbSet<PersonalTrainer> PTdataBase => _db.PersonalTrainers;

        public async Task<Inscricao?> GetInscricaoAtualDoCliente(int clienteId)
        {
            return await DataBase.FirstOrDefaultAsync(i =>
                i.ClienteId == clienteId &&
                (i.Estado == EstadoInscricao.Pendente || i.Estado == EstadoInscricao.Ativa)
            );
        }
        public async Task<Inscricao?> GetByIdAsync(int id)
        {
            return await DataBase.FindAsync(id);
        }

        // Pedidos pendentes recebidos por um PT (para AceitarInscricao/RecusarInscricao)
        public async Task<List<Inscricao>> GetPendentesDoPtAsync(int ptId)
        {
            return await DataBase
                .Where(i => i.PersonalTrainerId == ptId && i.Estado == EstadoInscricao.Pendente)
                .ToListAsync();
        }

        // Clientes ativos de um PT (para GetClients)
        public async Task<List<Inscricao>> GetAtivasDoPtAsync(int ptId)
        {
            return await DataBase
                .Where(i => i.PersonalTrainerId == ptId && i.Estado == EstadoInscricao.Ativa)
                .ToListAsync();
        }

        // Pendentes mais antigas que o limite (R21.1: 24h)
        public async Task<List<Inscricao>> GetPendentesExpiradasAsync(DateTime limite)
        {
            return await DataBase
                .Where(i => i.Estado == EstadoInscricao.Pendente && i.DataPedido < limite)
                .ToListAsync();
        }

    }
}
