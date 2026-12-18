using FitTrack.Database.Models;
using FitTrack.Database.Repositories;

namespace FitTrack.Server.Services
{
    public class GerirCatalogoService(PersonalTrainersRepository PtRep, ExercicioRepository ExeRep, WorkoutRepository WorkRep)
    {
        //gerir Exercicios
        public async Task<Exercicio> GetExercicioPtById(int exeId, int ptId)
        {
            var exe = ExeRep.Get(exeId);
            if(exe == null) throw new InvalidOperationException("Exercico Não Existe");
            if(exe.PersonalTrainerId != ptId) throw new InvalidOperationException("O pt não tem acesso a este Exercicio");

            return exe;
        }

        //public async Task<bool> CreateExercicioPt(int ptId, )
        {

        }

        //gerir Workouts
        public async Task<Workout> GetWorkoutPtById(int workId, int ptId)
        {
            var work = WorkRep.Get(workId);
            if (work == null) throw new InvalidOperationException("Workout Não Existe");
            if (work.PersonalTrainerId != ptId && !work.Publico) throw new InvalidOperationException("O pt não tem acesso a este Workout");
            return work;
        }

    }
}
