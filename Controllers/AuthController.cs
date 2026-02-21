using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OneToOneChat.Model;
//using OneToOneChat.Services;
using System.Security.Cryptography;
using System.Text;

namespace OneToOneChat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserService.UserStore _userStore;
        private readonly UserService.JwtService _jwtService;

        public AuthController(UserService.UserStore userStore, UserService.JwtService jwtService)
        {
            _userStore = userStore;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var existingUser = _userStore.GetByEmail(dto.Email);

            if (existingUser != null)
                return BadRequest("User already exists");

            var passwordHash = HashPassword(dto.Password);

            var user = _userStore.CreateUser(
                dto.Username,
                dto.Email,
                passwordHash);

            var token = _jwtService.GenerateToken(user);

            return Ok(new AuthResponseDto
            {
                Token = token,
                UserId = user.Id,
                Username = user.Username
            });
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _userStore.GetByEmail(dto.Email);

            if (user == null)
                return Unauthorized("Invalid email");

            if (user.PasswordHash != HashPassword(dto.Password))
                return Unauthorized("Invalid password");

            var token = _jwtService.GenerateToken(user);

            return Ok(new AuthResponseDto
            {
                Token = token,
                UserId = user.Id,
                Username = user.Username
            });
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();

            var bytes = sha.ComputeHash(
                Encoding.UTF8.GetBytes(password));

            return Convert.ToBase64String(bytes);
        }
    }
}
