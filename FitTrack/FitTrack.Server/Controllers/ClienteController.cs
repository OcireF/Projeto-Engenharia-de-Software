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
        private ClientesRepository userRep;
        private InscricoesService InsService;

        public ClienteController(ClientesRepository userRep, InscricoesService InsService)
        {
            this.userRep = userRep;
            this.InsService = InsService;
        }


        // GET api/cliente/workouts
        /*[HttpGet("workouts")] // do PT com inscrição ativa (R15)
        public async Task<ActionResult<List<Workout>>> GetWorkouts()
        {
            var idTexto = User.FindFirstValue(ClaimTypes.NameIdentifier); //pega o indentificador do cliente
            if (!int.TryParse(idTexto, out var clienteId)) //verifica o id se não for um int da Unauthorized
                return Unauthorized();

            var cliente = userRep.GetUser(clienteId);
            if(cliente == null)
                return Unauthorized();

            //TODO: pegar o pt do cliente


        }*/
        // GET api/cliente/historico
        //public bool Check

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

        /*public ActionResult<Cliente> GetCliente(int ClientId)
        {
            var idTexto = User.FindFirstValue(ClaimTypes.NameIdentifier); //pega o indentificador do cliente
            if (!int.TryParse(idTexto, out var clienteId)) //verifica o id se não for um int da Unauthorized
                return Unauthorized();

            return userRep.Get(clienteId);
        }*/

        private int? GetClienteId() //get ClienteId para verificar se é "Unauthorized"
        {
            var idTexto = User.FindFirstValue(ClaimTypes.NameIdentifier); //pega o indentificador do Cliente

            if (!int.TryParse(idTexto, out var clienteId)) //verifica o id se não for um int da Unauthorized
                return null;

            return clienteId;
        }
    }
}
