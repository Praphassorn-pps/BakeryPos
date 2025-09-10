using BakeryPOS.Api.Models;
using BakeryPOS.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BakeryPOS.Api.Controllers
{
    using Microsoft.AspNetCore.Cors;

    [ApiController]
    [Route("api/auth")]
    [EnableCors("AllowFrontend")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        public AuthController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // POST: /api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            // TODO: Validate, hash password, check duplicate, save user
            await _userRepository.AddAsync(user);
            return Ok(new { message = "ลงทะเบียนสำเร็จ" });
        }

        public class LoginRequest
        {
            public string? Username { get; set; }
            public string? Password { get; set; }
        }

        // POST: /api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            if (string.IsNullOrEmpty(login.Username) || string.IsNullOrEmpty(login.Password))
            {
                return BadRequest(new { message = "กรุณากรอก username และ password" });
            }
            var user = await _userRepository.GetByUsernameAsync(login.Username);
            if (user == null || user.PasswordHash != login.Password)
            {
                return Unauthorized(new { message = "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง" });
            }
            // TODO: สร้าง JWT token
            return Ok(new { token = "jwt-token-placeholder" });
        }
    }
}
