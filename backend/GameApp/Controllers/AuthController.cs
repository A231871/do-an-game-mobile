using GameApp.Core.Dtos;
using GameApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var (success, message, user) = await _authService.Register(registerDto);
            if (!success)
            {
                return BadRequest(new { message });
            }
            var token = _authService.GenerateJwtToken(user!);
            return Ok(new { token, user });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var (success, token, user) = await _authService.Login(loginDto);
            if (!success)
            {
                return Unauthorized(new { message = token });
            }
            return Ok(new { token, user });
        }
    }
}