using FitTrack.Database.Models;
using FitTrack.Database.Models.Utilizadores;
using FitTrack.Database.Repositories;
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

        // POST api/clients/inscricao
        [HttpPost("inscricao")]
        public async Task<ActionResult<bool>> CriarInscricao([FromBody]int ptId)
        {
            var idTexto = User.FindFirstValue(ClaimTypes.NameIdentifier); //pega o indentificador do cliente
            if (!int.TryParse(idTexto, out var clienteId)) //verifica o id se não for um int da Unauthorized
                return Unauthorized();

            await InsService.CreateInscricao(clienteId, ptId);
            return Ok(true);
        }

        /*public ActionResult<Cliente> GetCliente(int ClientId)
        {
            var idTexto = User.FindFirstValue(ClaimTypes.NameIdentifier); //pega o indentificador do cliente
            if (!int.TryParse(idTexto, out var clienteId)) //verifica o id se não for um int da Unauthorized
                return Unauthorized();

            return userRep.Get(clienteId);
        }*/

    }
}
