using Microsoft.AspNetCore.Mvc;
using SMGBackend.Models;
using SMGBackend.Services;

namespace SMGBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly DatabaseService _db;

        public AdminController(DatabaseService db)
        {
            _db = db;
        }

        [HttpGet("users")]
        public IActionResult GetUsers()
        {
            return Ok(_db.GetAllUsers());
        }

        [HttpPost("role")]
        public IActionResult UpdateRole([FromBody] UpdateRoleRequest req)
        {
            _db.UpdateUserRole(req.UserId, req.Role == "admin", req.Role == "ceo", req.Role);
            return Ok();
        }

        [HttpPost("addmoney")]
        public IActionResult AddMoney([FromBody] AddMoneyRequest req)
        {
            _db.AddMoney(req.UserId, req.Amount);
            return Ok();
        }

        [HttpDelete("users/{id}")]
        public IActionResult DeleteUser(int id)
        {
            _db.DeleteUser(id);
            return Ok();
        }

        [HttpDelete("games/{id}")]
        public IActionResult DeleteGame(int id)
        {
            _db.DeleteGame(id);
            return Ok();
        }

        public class UpdateRoleRequest
        {
            public int UserId { get; set; }
            public string Role { get; set; } = "";
        }

        public class AddMoneyRequest
        {
            public int UserId { get; set; }
            public decimal Amount { get; set; }
        }
    }
}
