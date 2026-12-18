using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FitTrack.Database.Repositories.Base
{
    public abstract class RepositoryBase<T> where T:class
    {
        protected FitTrackDbContext _db;
        public RepositoryBase(FitTrackDbContext db)
        {
            this._db = db;
        }
        protected abstract DbSet<T> DataBase { get; }

        public IQueryable<T> GetALL() //get all T
        {
            return DataBase.AsQueryable();
        }
        public T? Get(int id) //get T
        {
            return DataBase.Find(id);
        }
        public bool Add(T dados) //add rows
        {
            DataBase.Add(dados);
            int changes = _db.SaveChanges();
            return changes > 0;
        }
        public bool Update(T dados) //update rows
        {
            DataBase.Update(dados);
            int changes = _db.SaveChanges();
            return changes > 0;
        }
        public bool Delete(T dados) //deletes rows
        {
            DataBase.Remove(dados);
            int changes = _db.SaveChanges();
            return changes > 0;
        }
    }
}
