using Microsoft.AspNetCore.Mvc;
using SMGBackend.Models;
using SMGBackend.Services;

namespace SMGBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommunityController : ControllerBase
    {
        private readonly DatabaseService _db;

        public CommunityController(DatabaseService db)
        {
            _db = db;
        }

        [HttpGet("announcements")]
        public IActionResult GetAnnouncements()
        {
            return Ok(_db.GetAnnouncements());
        }

        [HttpPost("announcements")]
        public IActionResult AddAnnouncement([FromBody] Announcement a)
        {
            _db.AddAnnouncement(a);
            return Ok(a);
        }

        [HttpDelete("announcements/{id}")]
        public IActionResult DeleteAnnouncement(int id)
        {
            _db.DeleteAnnouncement(id);
            return Ok();
        }

        [HttpGet("theme")]
        public IActionResult GetTheme()
        {
            return Ok(new { Theme = _db.GetGlobalSetting("active_theme", "DarkTheme") });
        }

        [HttpPost("theme")]
        public IActionResult SetTheme([FromBody] SetThemeRequest req)
        {
            _db.SetGlobalSetting("active_theme", req.Theme);
            return Ok();
        }

        public class SetThemeRequest
        {
            public string Theme { get; set; } = "DarkTheme";
        }
    }
}
