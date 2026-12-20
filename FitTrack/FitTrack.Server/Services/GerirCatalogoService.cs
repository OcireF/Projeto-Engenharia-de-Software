using FitTrack.Database.Models;
using FitTrack.Database.Repositories;
using FitTrack.Server.DTOs;

namespace FitTrack.Server.Services
{
    public class GerirCatalogoService(PersonalTrainersRepository PtRep, ExercicioRepository ExeRep, WorkoutRepository WorkRep, InscricoesService InsService)
    {
        #region Exercicios
        //gerir Exercicios
        public async Task<Exercicio> GetExercicioPtById(int exeId, int ptId)
        {
            var exe = ExeRep.Get(exeId);
            if(exe == null) throw new InvalidOperationException("Exercico Não Existe");
            if(exe.PersonalTrainerId != ptId) throw new InvalidOperationException("O pt não tem acesso a este Exercicio");

            return exe;
        }
        public async Task<List<Exercicio>> GetExercicioPtById(int ptId)
        {
            return await ExeRep.GetAllExercicosFromPt(ptId);
        }
        public async Task<Exercicio> CreateExercicioPt(int ptId, CriarExercicioDto dto)
        {
            // Nome único por PT (R11), além do índice único na BD
            if (ExeRep.ExisteNome(ptId, dto.Nome))
                throw new InvalidOperationException("Já existe um exercício com esse nome");

            var exe = new Exercicio
            {
                PersonalTrainerId = ptId,       // vem do token, não do DTO
                Nome = dto.Nome.Trim(),
                Descricao = dto.Descricao?.Trim(),
                GrupoMuscular = dto.GrupoMuscular,
                Instrucoes = dto.Instrucoes.Trim(),
                ImagemPath = dto.ImagemPath,
                Ativo = true
            };

            await ExeRep.AddAsync(exe);   // adiciona ao Repository
            return exe;
        }
        public async Task<Exercicio> UpdateExercicioPt(int exeId, int ptId, CriarExercicioDto dto)
        {
            // já valida que existe e que pertence ao PT (R13)
            var exe = await GetExercicioPtById(exeId, ptId);

            var nome = dto.Nome.Trim();

            // nome único por PT (R11), ignorando o próprio exercício
            if (nome != exe.Nome && ExeRep.ExisteNome(ptId, nome))
                throw new InvalidOperationException("Já existe um exercício com esse nome");

            exe.Nome = nome;
            exe.Descricao = dto.Descricao?.Trim();
            exe.GrupoMuscular = dto.GrupoMuscular;
            exe.Instrucoes = dto.Instrucoes.Trim();

            await ExeRep.Update(exe);   // update exercicio
            return exe;
        }
        public async Task DeleteExercicioPt(int exeId, int ptId)
        {
            // valida que existe e que pertence ao PT (R13)
            var exe = await GetExercicioPtById(exeId, ptId);

            // R12: não pode ser removido se estiver em algum workout
            if (await WorkRep.ExercicioEstaEmUso(exe.Id))
                throw new InvalidOperationException("O exercício está incluído em workouts e não pode ser removido");

            await ExeRep.Delete(exe);
        }
        #endregion

        #region Workouts
        //gerir Workouts
        public async Task<WorkoutDto> GetWorkoutPtById(int workId, int ptId)
        {
            var work = WorkRep.Get(workId);
            if (work == null) throw new InvalidOperationException("Workout Não Existe");
            if (work.PersonalTrainerId != ptId && !work.Publico) throw new InvalidOperationException("O pt não tem acesso a este Workout");
            return new WorkoutDto(work);
        }
        public async Task<List<WorkoutDto>> GetWorkoutsPt(int ptId)
        {
            var workouts = await WorkRep.GetAllWorkoutsFromPt(ptId);
            return workouts.Select(workout => new WorkoutDto(workout)).ToList();
        }
        public async Task<WorkoutDto> CreateWorkoutPt(int ptId, CriarWorkoutDto dto)
        {
            // Nome único por PT (R11 -> é apenas para o exercicio mas quero estenter ao Workout), além do índice único na BD
            if (await WorkRep.ExisteNome(ptId, dto.Nome))
                throw new InvalidOperationException("Já existe um workout com esse nome");

            if (!Enum.TryParse<CategoriaWorkout>(dto.Categoria, ignoreCase: true, out var categoria) //get a categoria string para o valor do enum
                    || !Enum.IsDefined(typeof(CategoriaWorkout), categoria)) //isto é para caso o resultado tenho um valor fora 
                throw new InvalidOperationException("Categoria inválida");

            if (dto.Exercicios.Count < 1 || dto.Exercicios.Count > 20)   // R14
                throw new InvalidOperationException("Um workout tem entre 1 e 20 exercícios");

            if (dto.Exercicios.Select(e => e.Ordem).Distinct().Count() != dto.Exercicios.Count)
                throw new InvalidOperationException("Há ordens repetidas");

            //get os exercicios relacionados
            var ids = dto.Exercicios.Select(e => e.ExercicioId).Distinct().ToList();
            var exerciciosPt = await ExeRep.GetByIdsDoPt(ptId, ids);

            //criar o obj
            var workout = new Workout
            {
                PersonalTrainerId = ptId,
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Categoria = categoria,
                Publico = dto.Publico,
                Exercicios = dto.Exercicios
                    .Select(e => new ExercicioWorkout
                    {
                        ExercicioId = e.ExercicioId,
                        Exercicio = exerciciosPt.First(x => x.Id == e.ExercicioId),
                        Ordem = e.Ordem,
                        Series = e.Series,
                        Repeticoes = e.Repeticoes,
                        DuracaoSegundos = e.DuracaoSegundos
                    })
                    .ToList()
            };

            //salvar os dados no repositorio
            await WorkRep.AddAsync(workout); // Add + SaveChanges no repositório

            return new WorkoutDto(workout);
        }
        public async Task<WorkoutDto> UpdateWorkoutPt(int workId, int ptId, CriarWorkoutDto dto)
        {
            var work = WorkRep.Get(workId);
            if (work == null) throw new InvalidOperationException("Workout Não Existe");
            if (work.PersonalTrainerId != ptId) throw new InvalidOperationException("O pt não tem acesso a este Workout");

            if(work.Nome != dto.Nome) //new name
            {
                if (await WorkRep.ExisteNome(ptId, dto.Nome))
                    throw new InvalidOperationException("Já existe um workout com esse nome");
            }

            if (!Enum.TryParse<CategoriaWorkout>(dto.Categoria, ignoreCase: true, out var categoria) //get a categoria string para o valor do enum
                    || !Enum.IsDefined(typeof(CategoriaWorkout), categoria)) //isto é para caso o resultado tenho um valor fora 
                throw new InvalidOperationException("Categoria inválida");

            if (dto.Exercicios.Count < 1 || dto.Exercicios.Count > 20)   // R14
                throw new InvalidOperationException("Um workout tem entre 1 e 20 exercícios");

            if (dto.Exercicios.Select(e => e.Ordem).Distinct().Count() != dto.Exercicios.Count)
                throw new InvalidOperationException("Há ordens repetidas");

            foreach (var e in dto.Exercicios)                            // R14.1
            {
                if (e.Repeticoes == null && e.DuracaoSegundos == null)
                    throw new InvalidOperationException("Cada exercício precisa de repetições ou duração");
            }

            // R13: todos os exercícios têm de ser deste PT
            var ids = dto.Exercicios.Select(e => e.ExercicioId).Distinct().ToList();
            var exerciciosPt = await ExeRep.GetByIdsDoPt(ptId, ids);
            if (exerciciosPt.Count != ids.Count)
                throw new InvalidOperationException("Algum exercício não existe no teu catálogo");

            work.Nome = dto.Nome;
            work.Descricao = dto.Descricao;
            work.Categoria = categoria;
            work.Publico = dto.Publico;

            work.Exercicios.Clear();   // os antigos ficam órfãos e o EF apaga-os no SaveChanges
            foreach (var e in dto.Exercicios)
            {
                work.Exercicios.Add(new ExercicioWorkout
                {
                    ExercicioId = e.ExercicioId,
                    Exercicio = exerciciosPt.First(x => x.Id == e.ExercicioId),
                    Ordem = e.Ordem,
                    Series = e.Series,
                    Repeticoes = e.Repeticoes,
                    DuracaoSegundos = e.DuracaoSegundos
                });
            }
            await WorkRep.Update(work);   // SaveChangesAsync no repositório

            return new WorkoutDto(work);
        }
        public async Task DeleteWorkoutPt(int workId, int ptId)
        {
            var work = WorkRep.Get(workId);
            if (work == null) throw new InvalidOperationException("Workout Não Existe");
            if (work.PersonalTrainerId != ptId && !work.Publico) throw new InvalidOperationException("O pt não tem acesso a este Workout");
            await WorkRep.Delete(work);
        }
        #endregion

        //Cliente
        public async Task<List<WorkoutDto>> GetWorkoutsDoPtDoCliente(int clienteId)
        {
            var inscricaoAtual = await InsService.GetInscricaoAtual(clienteId);

            var workouts = await WorkRep.GetAllWorkoutsFromPt(inscricaoAtual.PersonalTrainerId);
            return workouts.Select(w => new WorkoutDto(w)).ToList();
        }

        public async Task<List<WorkoutDto>> GetWorkoutsPublicos()
        {
            var workouts = await WorkRep.GetAllPublicWorkouts();
            return workouts.Select(w => new WorkoutDto(w)).ToList();
        }

        public async Task<WorkoutDto> GetRandomWorkout(int clienteId)
        {
            var inscricaoAtual = await InsService.GetInscricaoAtual(clienteId);
            var workouts = await WorkRep.GetDisponiveisParaCliente(inscricaoAtual.PersonalTrainerId);
            if (workouts == null || workouts.Count == 0)
                throw new InvalidOperationException("Não existem workouts disponíveis.");

            var random = Random.Shared;
            var index = random.Next(workouts.Count);

            return new WorkoutDto(workouts[index]);
        }

    }
}
