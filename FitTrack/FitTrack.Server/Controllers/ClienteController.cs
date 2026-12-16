using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitTrack.Server.Controllers
{
    [ApiController]
    [Route("api/cliente")]
    [Authorize(Roles = "Cliente")]
    public class ClienteController : Controller
    {
        // GET api/cliente/workouts
        // GET api/cliente/historico
    }
}
