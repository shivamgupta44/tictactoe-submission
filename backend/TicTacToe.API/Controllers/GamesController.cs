using Microsoft.AspNetCore.Mvc;
using TicTacToe.API.Models;
using TicTacToe.API.Services;

namespace TicTacToe.API.Controllers
{
    [ApiController]
    [Route("api/games")]
    public class GamesController : ControllerBase
    {
        private readonly GameService _svc;

        public GamesController(GameService svc)
        {
            _svc = svc;
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateGameDto dto)
        {
            var game = _svc.Create(dto.Mode ?? "TwoPlayer");
            return Ok(ToDto(game));
        }

        [HttpGet("{id}")]
        public IActionResult Get(string id)
        {
            var game = _svc.Get(id);
            if (game == null) return NotFound(new { error = "Not found" });
            return Ok(ToDto(game));
        }

        [HttpPost("{id}/moves")]
        public IActionResult Move(string id, [FromBody] MoveDto dto)
        {
            var (game, err) = _svc.Move(id, dto.Player, dto.Row, dto.Col);
            if (game == null) return NotFound(new { error = err });
            if (err != null) return BadRequest(new { error = err });
            return Ok(ToDto(game));
        }

        [HttpPost("{id}/undo")]
        public IActionResult Undo(string id)
        {
            var (game, err) = _svc.Undo(id);
            if (game == null) return NotFound(new { error = err });
            if (err != null) return BadRequest(new { error = err });
            return Ok(ToDto(game));
        }

        [HttpPost("{id}/reset")]
        public IActionResult Reset(string id)
        {
            try
            {
                var game = _svc.Reset(id);
                return Ok(ToDto(game));
            }
            catch
            {
                return NotFound(new { error = "Not found" });
            }
        }

        private static object ToDto(Game g) => new
        {
            g.Id,
            g.Board,
            g.CurrentPlayer,
            g.Mode,
            g.Status,
            g.Winner,
            g.WinningCells,
            MoveHistory = g.Moves.Select(m => new
            {
                m.Number,
                m.Player,
                m.Position,
                m.Row,
                m.Col
            })
        };
    }

    public class CreateGameDto
    {
        public string? Mode { get; set; }
    }

    public class MoveDto
    {
        public string Player { get; set; } = "";
        public int Row { get; set; }
        public int Col { get; set; }
    }
}
