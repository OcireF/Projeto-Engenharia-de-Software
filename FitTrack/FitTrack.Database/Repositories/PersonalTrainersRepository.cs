using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FitTrack.Database.Repositories
{
    public class PersonalTrainersRepository(FitTrackDbContext db) : RepositoryBase<PersonalTrainer>(db)
    {
        protected override DbSet<PersonalTrainer> DataBase => _db.PersonalTrainers;

        // Personal Trainer tem conta ativa
        public async Task<bool> IsPersonalTrainerAtive(int ptId)
        {
            PersonalTrainer? pt = await DataBase.FindAsync(ptId);
            if (pt == null || pt.State != AccountState.ativada)
                return false;
            else
                return true;
        }
    }
}
