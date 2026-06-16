using Microsoft.AspNetCore.Mvc;
using TicTacToe.API.Services;

namespace TicTacToe.API.Controllers
{
    [ApiController]
    [Route("api/scoreboard")]
    public class ScoreboardController : ControllerBase
    {
        private readonly GameService _svc;

        public ScoreboardController(GameService svc)
        {
            _svc = svc;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_svc.GetScore());

        [HttpPost("reset")]
        public IActionResult Reset()
        {
            _svc.ResetScore();
            return Ok(_svc.GetScore());
        }
    }
}
