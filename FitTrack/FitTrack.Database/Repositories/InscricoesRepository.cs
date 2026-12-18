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

        public Inscricao? GetInscricaoAtualDoCliente(int clienteId)
        {
            return _db.Inscricoes.FirstOrDefault(i =>
                i.ClienteId == clienteId &&
                (i.Estado == EstadoInscricao.Pendente || i.Estado == EstadoInscricao.Ativa)
            );
        }
    }
}
