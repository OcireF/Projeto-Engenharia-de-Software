using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FitTrack.Database.Repositories
{
    public class WorkoutRepository(FitTrackDbContext db) : RepositoryBase<Workout>(db)
    {
        protected override DbSet<Workout> DataBase => _db.Workouts;
    }
}
