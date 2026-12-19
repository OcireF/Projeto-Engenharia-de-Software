using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FitTrack.Database.Repositories
{
    public class HistoricoRepository(FitTrackDbContext db) : RepositoryBase<ExecucaoWorkout>(db)
    {
        protected override DbSet<ExecucaoWorkout> DataBase => _db.ExecucaoWorkouts;

        public async Task<List<ExecucaoWorkout>> GetHistoricoCliente(int ClienteId)
        {
            return await DataBase.Where(e => e.ClienteId == ClienteId).ToListAsync();
        }
    }
}
