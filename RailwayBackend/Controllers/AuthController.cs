using Microsoft.AspNetCore.Mvc;
using SMGBackend.Models;
using SMGBackend.Services;
using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;

namespace SMGBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly DatabaseService _db;

        public AuthController(DatabaseService db)
        {
            _db = db;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = _db.GetUserByUsername(req.Username);
            if (user == null) return Unauthorized("Invalid credentials");

            bool valid = await VerifyPasswordAsync(req.Password, user.PasswordHash);
            if (!valid) return Unauthorized("Invalid credentials");
            
            user.LastLogin = DateTime.UtcNow;
            _db.UpdateUser(user);
            return Ok(user);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            var existing = _db.GetUserByUsername(req.Username);
            if (existing != null) return BadRequest("User already exists");
            
            string hash = await HashPasswordAsync(req.Password);

            bool isCeoAdmin = req.Email.Equals("kubajesmrad@gmail.com", StringComparison.OrdinalIgnoreCase);

            var user = new User
            {
                Username = req.Username,
                Email = req.Email,
                PasswordHash = hash,
                IsAdmin = isCeoAdmin,
                IsCeo = isCeoAdmin,
                Role = isCeoAdmin ? "ceo" : "user",
                CreatedAt = DateTime.UtcNow,
                LastLogin = DateTime.UtcNow
            };
            
            _db.CreateUser(user);
            return Ok(user);
        }

        private async Task<string> HashPasswordAsync(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 4,
                MemorySize = 65536,
                Iterations = 3
            };
            byte[] hash = await argon2.GetBytesAsync(32);
            return $"$argon2id${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        private async Task<bool> VerifyPasswordAsync(string password, string storedHash)
        {
            try
            {
                var parts = storedHash.Split('$');
                if (parts.Length != 4) return false;

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash = Convert.FromBase64String(parts[3]);

                var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
                {
                    Salt = salt,
                    DegreeOfParallelism = 4,
                    MemorySize = 65536,
                    Iterations = 3
                };

                byte[] computedHash = await argon2.GetBytesAsync(32);
                return CryptographicOperations.FixedTimeEquals(computedHash, expectedHash);
            }
            catch { return false; }
        }

        public class LoginRequest
        {
            public string Username { get; set; } = "";
            public string Password { get; set; } = "";
        }

        public class RegisterRequest
        {
            public string Username { get; set; } = "";
            public string Email { get; set; } = "";
            public string Password { get; set; } = "";
        }
    }
}
