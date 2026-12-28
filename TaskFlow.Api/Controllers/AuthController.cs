using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Application.DTOs.Auth;
namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController:ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequest request)
        {
            await _authService.RegisterAsync(request);

            return StatusCode(201, new
            {
                message = "User registered successfully."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request)
        {
            var token = await _authService.LoginAsync(request);

            return Ok(new
            {
                token = token
            });
        }
    }
}
