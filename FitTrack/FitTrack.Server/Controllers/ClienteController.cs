using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories;
using FitTrack.Server.DTOs;
using FitTrack.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitTrack.Server.Controllers
{
    [ApiController]
    [Route("api/cliente")]
    [Authorize(Roles = "Cliente")]
    public class ClienteController : Controller
    {
        //private ClientesRepository userRep;
        private InscricoesService InsService;
        private GerirCatalogoService CatalgoService;
        private HistoricoService historicoService;

        public ClienteController(InscricoesService InsService, GerirCatalogoService CatalgoService, HistoricoService historicoService)
        {
            this.InsService = InsService;
            this.CatalgoService = CatalgoService;
            this.historicoService = historicoService;
        }

        #region getWorkouts
        [HttpGet("workouts/pt")]
        public async Task<ActionResult<List<WorkoutDto>>> GetWorkoutsDoPtDoCliente()
        {
            int? clienteId = GetClienteId();
            if (clienteId == null) return Unauthorized();

            List<WorkoutDto> workouts;

            try
            {
                workouts = await CatalgoService.GetWorkoutsDoPtDoCliente(clienteId.Value);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok(workouts);
        }

        [HttpGet("workouts/publicos")]
        public async Task<ActionResult<List<WorkoutDto>>> GetWorkoutsPublicos()
        {
            try
            {
                var workouts = await CatalgoService.GetWorkoutsPublicos();
                return Ok(workouts);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("workouts/random")]
        public async Task<ActionResult<WorkoutDto>> GetRandomWorkout()
        {
            int? clienteId = GetClienteId();
            if (clienteId == null) return Unauthorized();

            WorkoutDto workout;
            try
            {
                workout = await CatalgoService.GetRandomWorkout(clienteId.Value);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok(workout);
        }
        #endregion

        #region inscricao
        // GET api/clients/personaltrainers

        [HttpGet("personaltrainers")]
        public async Task<ActionResult<List<PersonalTrainerDto>>> GetPersonalTrainersAtivos()
        {
            int? clienteId = GetClienteId();
            if (clienteId == null) return Unauthorized();

            var pts = await InsService.GetPersonalTrainersAtivos();

            return Ok(pts);
        }

        //GET api/clients/inscricao
        [HttpGet("inscricao")]
        public async Task<ActionResult<InscricaoClienteDTO>> GetInscricaoAtual() //GetInscricaoAtual
        {
            int? clienteId = GetClienteId();
            if (clienteId == null) return Unauthorized();

            Inscricao inscricao;
            try
            {
                inscricao = await InsService.GetInscricaoAtual(clienteId.Value);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok(new InscricaoClienteDTO(inscricao));
        }


        // POST api/clients/inscricao
        [HttpPost("inscricao")]
        public async Task<ActionResult> CriarInscricao(int ptId) //InscreverPersonalTrainer 
        {
            int? clienteId = GetClienteId();
            if (clienteId == null) return Unauthorized();

            try
            {
                await InsService.CreateInscricao(clienteId.Value, ptId);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok();
        }

        // POST api/clients/inscricao
        [HttpPost("cancelarInscricao")]
        public async Task<ActionResult> CancelarInscricao() 
        {
            int? clienteId = GetClienteId();
            if (clienteId == null) return Unauthorized();

            try
            {
                await InsService.CancelarInscricao(clienteId.Value);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok();
        }
        #endregion

        #region historico
        // POST api/cliente/historico/{workoutId}
        [HttpPost("historico/{workoutId:int}")]
        public async Task<ActionResult<ExecucaoWorkoutDto>> PostWorkoutHistorico(int workoutId) //PostWorkoutHistorico
        {
            int? clienteId = GetClienteId();
            if (clienteId == null) return Unauthorized();

            try
            {
                var execucao = await historicoService.PostWorkoutHistorico(clienteId.Value, workoutId);
                return Ok(execucao);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET api/cliente/historico
        [HttpGet("historico")]
        public async Task<ActionResult<List<ExecucaoWorkoutDto>>> GetHistorico() //GetHistorico
        {
            int? clienteId = GetClienteId();
            if (clienteId == null) return Unauthorized();

            var historico = await historicoService.GetHistorico(clienteId.Value);
            return Ok(historico);
        }
        #endregion

        private int? GetClienteId() //get ClienteId para verificar se é "Unauthorized"
        {
            var idTexto = User.FindFirstValue(ClaimTypes.NameIdentifier); //pega o indentificador do Cliente

            if (!int.TryParse(idTexto, out var clienteId)) //verifica o id se não for um int da Unauthorized
                return null;

            return clienteId;
        }
    }
}
