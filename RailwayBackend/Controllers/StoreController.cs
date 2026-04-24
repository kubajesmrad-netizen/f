using Microsoft.AspNetCore.Mvc;
using SMGBackend.Models;
using SMGBackend.Services;

namespace SMGBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoreController : ControllerBase
    {
        private readonly DatabaseService _db;

        public StoreController(DatabaseService db)
        {
            _db = db;
        }

        [HttpGet("games")]
        public IActionResult GetGames()
        {
            return Ok(_db.GetAllGames());
        }

        [HttpGet("owned/{userId}")]
        public IActionResult GetOwnedGames(int userId)
        {
            return Ok(_db.GetOwnedGames(userId));
        }

        [HttpGet("owns/{userId}/{gameId}")]
        public IActionResult UserOwnsGame(int userId, int gameId)
        {
            return Ok(_db.UserOwnsGame(userId, gameId));
        }

        [HttpPost("add")]
        public IActionResult AddGame([FromBody] Game game)
        {
            _db.AddGame(game);
            return Ok(game);
        }

        [HttpPost("buy")]
        public IActionResult BuyGame([FromBody] BuyRequest req)
        {
            // Simple authorization missing, normally check JWT
            var games = _db.GetAllGames();
            var game = games.FirstOrDefault(g => g.Id == req.GameId);
            if (game == null) return NotFound("Game not found");

            if (_db.UserOwnsGame(req.UserId, req.GameId)) return BadRequest("Already owned");

            if (game.Price > 0)
            {
                bool success = _db.DeductMoney(req.UserId, game.Price);
                if (!success) return BadRequest("Insufficient funds");
            }

            _db.PurchaseGame(req.UserId, req.GameId, game.Price);
            return Ok(new { Success = true, WalletDeducted = game.Price });
        }

        public class BuyRequest
        {
            public int UserId { get; set; }
            public int GameId { get; set; }
        }
    }
}
