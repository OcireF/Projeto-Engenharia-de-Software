using FitTrack.Database.Models;
using FitTrack.Database.Repositories;

namespace FitTrack.Server.Services
{
    public class GerirCatalogoService(PersonalTrainersRepository PtRep, ExercicioRepository ExeRep, WorkoutRepository WorkRep)
    {
        //gerir Exercicios
        public async Task<Exercicio> GetExercicioPtById(int ExeId, int ptId)
        {
            var exe = await ExeRep.GetByIdAndPtId(ExeId, ptId);
            if(exe == null) throw new InvalidOperationException("Exercico Não Existe ou não pertence a este PT");
            return exe;
        }


        //gerir Workouts
        public async Task<Workout> GetWorkoutPtById(int ExeId)
        {
            var work = WorkRep.Get(ExeId);
            if (work == null) throw new InvalidOperationException("Workout Não Existe");
            return work;
        }

    }
}
