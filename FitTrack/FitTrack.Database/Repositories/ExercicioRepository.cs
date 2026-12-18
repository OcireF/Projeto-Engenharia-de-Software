using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FitTrack.Database.Repositories
{
    public class ExercicioRepository(FitTrackDbContext db) : RepositoryBase<Exercicio>(db)
    {
        protected override DbSet<Exercicio> DataBase => _db.Exercicios;

        /*public async Task<Exercicio?> GetByIdAndPtId(int exeId, int ptId)
        {
            return await DataBase
                .FirstOrDefaultAsync(e => e.Id == exeId && e.PersonalTrainerId == ptId);
        }*/
    }
}
