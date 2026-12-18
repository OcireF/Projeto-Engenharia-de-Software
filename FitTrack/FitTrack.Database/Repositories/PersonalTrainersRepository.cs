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
    }
}
