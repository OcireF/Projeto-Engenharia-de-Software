namespace FitTrack.Server.DTOs
{
    public sealed record ExecucaoWorkoutDto(int Id, int WorkoutId, string NomeWorkout, DateOnly DataRealizado);
}
