using FitTrack.Database.Models;
using FitTrack.Database.Repositories;
using FitTrack.Server.DTOs;
using FitTrack.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitTrack.Server.Controllers
{
    [ApiController]
    [Route("api/personalTrainer")]
    [Authorize(Roles = "PersonalTrainer")]
    public class PersonalTrainerController : Controller
    {
        private InscricoesService InsService;
        public PersonalTrainerController(InscricoesService InsService)
        {
            this.InsService = InsService;
        }

        [HttpGet("inscricoesPendentes")]
        public async Task<ActionResult<List<InscricaoAoPtDTO>>> GetInscricoesPendentes()
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();

            List<Inscricao> inscricoes; //onde guarda as inscricoes
            try
            {
                inscricoes = await InsService.GetPendentesPt(ptId.Value);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok(inscricoes.Select(i => new InscricaoAoPtDTO(i))); //tranforma num DTO
        }

        [HttpGet("inscricoesAtivas")]
        public async Task<ActionResult<List<InscricaoAoPtDTO>>> GetInscricoesAtivas()
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();

            List<Inscricao> inscricoes; //onde guarda as inscricoes
            try
            {
                inscricoes = await InsService.GetAtivasPt(ptId.Value);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok(inscricoes.Select(i => new InscricaoAoPtDTO(i))); //tranforma num DTO
        }


        [HttpPost("aceitarInscricao")]
        public async Task<ActionResult> AceitarInscricao(int inscricaoId) //AceitarInscricao
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();

            try
            {
                await InsService.AceitarInscricao(inscricaoId, ptId.Value);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok();
        }

        [HttpPost("recusarInscricao")]
        public async Task<ActionResult> RecusarInscricao(int inscricaoId) //RecusarInscricao
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();

            try
            {
                await InsService.RecusarInscricao(inscricaoId, ptId.Value);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok();
        }

        private int? GetPtId() //get PtId para verificar se é "Unauthorized"
        {
            var idTexto = User.FindFirstValue(ClaimTypes.NameIdentifier); //pega o indentificador do pt

            if (!int.TryParse(idTexto, out var ptId)) //verifica o id se não for um int da Unauthorized
                return null;

            return ptId;
        }
    }
}
