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

        public ClienteController(InscricoesService InsService, GerirCatalogoService CatalgoService)
        {
            this.InsService = InsService;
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

        private int? GetClienteId() //get ClienteId para verificar se é "Unauthorized"
        {
            var idTexto = User.FindFirstValue(ClaimTypes.NameIdentifier); //pega o indentificador do Cliente

            if (!int.TryParse(idTexto, out var clienteId)) //verifica o id se não for um int da Unauthorized
                return null;

            return clienteId;
        }
    }
}
