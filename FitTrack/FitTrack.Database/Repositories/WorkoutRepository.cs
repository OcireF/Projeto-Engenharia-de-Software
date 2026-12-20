using FitTrack.Database.Models;
using FitTrack.Database.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Database.Repositories
{
    public class WorkoutRepository(FitTrackDbContext db) : RepositoryBase<Workout>(db)
    {
        protected override DbSet<Workout> DataBase => _db.Workouts;

        /*public async Task<Workout?> GetByIdAndPtId(int workId, int ptId) //getWorkout
        {
            return await DataBase
                .FirstOrDefaultAsync(w =>
                    w.Id == workId &&
                    w.PersonalTrainerId == ptId); //(w.PersonalTrainerId == ptId || w.Publico));
        }*/

        public async Task<bool> ExisteNome(int ptId, String workName)
        {
            return await DataBase.AnyAsync(e => e.PersonalTrainerId == ptId && e.Nome == workName);
        }

        private IQueryable<Workout> ComExercicios() =>
            DataBase
                .AsNoTracking()
                .Include(w => w.Exercicios.OrderBy(ew => ew.Ordem))
            .       ThenInclude(ew => ew.Exercicio);

        public async Task<List<Workout>> GetAllWorkoutsFromPt(int ptId)
        {
            return await ComExercicios()
                .Where(w => w.PersonalTrainerId == ptId)
                .ToListAsync();
        }

        public async Task<List<Workout>> GetAllPublicWorkouts()
        {
            return await ComExercicios()
                .Where(w => w.Publico == true)
                .ToListAsync();
        }

        public async Task<List<Workout>> GetDisponiveisParaCliente(int ptId)
        {
            return await ComExercicios()
                .Where(w => w.Publico == true || w.PersonalTrainerId == ptId)
                .ToListAsync();
        }

        public async Task<bool> ExercicioEstaEmUso(int exercicioId)
        {
            return await DataBase.AnyAsync(w =>
                w.Exercicios.Any(ew => ew.ExercicioId == exercicioId));
        }
    }
}
