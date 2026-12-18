using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FitTrack.Database.Repositories
{
    public class ClientesRepository(FitTrackDbContext db) : RepositoryBase<Cliente>(db)
    {
        protected override DbSet<Cliente> DataBase => _db.Clientes;
    }
}
