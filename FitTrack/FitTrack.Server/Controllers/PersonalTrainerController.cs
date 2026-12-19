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
        private GerirCatalogoService CatalogoService;
        private HistoricoService historicoService;
        public PersonalTrainerController(InscricoesService InsService, GerirCatalogoService CatalogoService, HistoricoService historicoService)
        {
            this.InsService = InsService;
            this.CatalogoService = CatalogoService;
            this.historicoService = historicoService;
        }
        #region Exercicios
        [HttpGet("exercicio/{exeid:int}")]
        public async Task<IActionResult> GetExercicio(int exeid)
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();
            try
            {
                var exe = await CatalogoService.GetExercicioPtById(exeid, ptId.Value);
                return Ok(exe);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("CatalogoExercicios")] //GetALL
        public async Task<IActionResult> GetAllExercicios()
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();
            try
            {
                var Exercicios = await CatalogoService.GetExercicioPtById(ptId.Value);
                return Ok(Exercicios);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("exercicio")]
        public async Task<IActionResult> CriarExercicio(CriarExercicioDto dto)
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();
            try
            {
                var exe = await CatalogoService.CreateExercicioPt(ptId.Value, dto);
                return CreatedAtAction(nameof(GetExercicio), new { exeid = exe.Id }, exe);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("exercicio/{exeid:int}")]
        public async Task<IActionResult> AtualizarExercicio(int exeid, CriarExercicioDto dto)
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();
            try
            {
                var exe = await CatalogoService.UpdateExercicioPt(exeid, ptId.Value, dto);
                return Ok(exe);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("exercicio/{exeid:int}")]
        public async Task<IActionResult> RemoverExercicio(int exeid)
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();

            try
            {
                await CatalogoService.DeleteExercicioPt(exeid, ptId.Value);
                return NoContent();   // erro 204
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region workouts
        [HttpGet("workout/{exeid:int}")]
        public async Task<IActionResult> GetWorkout(int exeid)
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();
            try
            {
                var exe = await CatalogoService.GetWorkoutPtById(exeid, ptId.Value);
                return Ok(exe);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("CatalogoWorkouts")] //GetALL
        public async Task<IActionResult> GetAllWorkouts()
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();
            try
            {
                var Workouts = await CatalogoService.GetWorkoutsPt(ptId.Value);
                return Ok(Workouts);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("workout")]
        public async Task<IActionResult> CriarWorkout(CriarWorkoutDto dto)
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();
            try
            {
                var exe = await CatalogoService.CreateWorkoutPt(ptId.Value, dto);
                return CreatedAtAction(nameof(GetWorkout), new { exeid = exe.Id }, exe);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("workout/{exeid:int}")]
        public async Task<IActionResult> AtualizarWorkout(int exeid, CriarWorkoutDto dto)
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();
            try
            {
                var exe = await CatalogoService.UpdateWorkoutPt(exeid, ptId.Value, dto);
                return Ok(exe);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("workout/{exeid:int}")]
        public async Task<IActionResult> RemoverWorkout(int exeid)
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();

            try
            {
                await CatalogoService.DeleteWorkoutPt(exeid, ptId.Value);
                return NoContent();   // erro 204
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region inscricoes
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


        [HttpPost("aceitarInscricao/{inscricaoId:int}")]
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

        [HttpPost("recusarInscricao/{inscricaoId:int}")]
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
        #endregion

        #region clientes
        // GET api/personalTrainer/clientes/{clienteId}/historico
        [HttpGet("clientes/{clienteId:int}/historico")]
        public async Task<ActionResult<List<ExecucaoWorkoutDto>>> GetHistoricoCliente(int clienteId) //GetHistoricoCliente
        {
            int? ptId = GetPtId();
            if (ptId == null) return Unauthorized();

            try
            {
                var historico = await historicoService.GetClientHistorico(ptId.Value, clienteId);
                return Ok(historico);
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
        #endregion

        private int? GetPtId() //get PtId para verificar se é "Unauthorized"
        {
            var idTexto = User.FindFirstValue(ClaimTypes.NameIdentifier); //pega o indentificador do pt

            if (!int.TryParse(idTexto, out var ptId)) //verifica o id se não for um int da Unauthorized
                return null;

            return ptId;
        }
    }
}
