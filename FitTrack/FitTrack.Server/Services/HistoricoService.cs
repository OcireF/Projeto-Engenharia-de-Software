using FitTrack.Database.Models;
using FitTrack.Database.Repositories;
using FitTrack.Server.DTOs;

namespace FitTrack.Server.Services
{
    public class HistoricoService(WorkoutRepository workRep, HistoricoRepository historicoRep, InscricoesService InsService)
    {
        // R19: só se guarda quando o cliente marca como completo (é este o pedido)
        public async Task<ExecucaoWorkoutDto> PostWorkoutHistorico(int clienteId, int workoutId)
        {
            var workout = workRep.Get(workoutId)
                ?? throw new KeyNotFoundException("Workout não encontrado.");

            // R15/R18: só workouts públicos ou do PT em que o cliente está inscrito (ativa)
            // ASSUNÇÃO: Workout tem Publico (bool) e PersonalTrainerId
            var acessivel = workout.Publico
                || (await InsService.GetInscricaoAtual(clienteId)).PersonalTrainerId == workout.PersonalTrainerId;

            if (!acessivel)
                throw new UnauthorizedAccessException("Workout não disponível para este cliente.");

            var execucao = new ExecucaoWorkout
            {
                ClienteId = clienteId,
                WorkoutId = workout.Id,
                NomeWorkout = workout.Nome,                       // R17: cópia do nome
                DataRealizado = DateOnly.FromDateTime(DateTime.UtcNow)
            };
            await historicoRep.AddAsync(execucao);

            return ToDto(execucao);
        }

        // R27 (implementado parcialmente): o cliente obtém o seu histórico e o PT só obtém históricos de clientes ativos.
        public async Task<List<ExecucaoWorkoutDto>> GetHistorico(int clienteId)
        {
            var lista = await historicoRep.GetHistoricoCliente(clienteId);
            return lista.Select(ToDto).ToList();
        }

        public async Task<List<ExecucaoWorkoutDto>> GetClientHistorico(int ptId,int clienteId)
        {
            var clientesPt = await InsService.GetAtivasPt(ptId);
            if(!clientesPt.Any(c => c.ClienteId == clienteId)) //verifica se é cliente dele
                throw new UnauthorizedAccessException("O cliente não é cliente do Personal Trainer");

            return await GetHistorico(clienteId);
        }

        private static ExecucaoWorkoutDto ToDto(ExecucaoWorkout e) =>
            new(e.Id, e.WorkoutId.Value, e.NomeWorkout, e.DataRealizado);
    }
}
