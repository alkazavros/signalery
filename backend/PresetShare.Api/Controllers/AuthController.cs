using Microsoft.AspNetCore.Mvc;
using PresetShare.Api.Application.Auth.DTO;
using PresetShare.Api.Application.Auth.Interfaces;

namespace PresetShare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> RegisterUser([FromBody] RegisterRequest request, CancellationToken cancellationToken = default)
        {
            var registerResponse = await _authService.RegisterAsync(request, cancellationToken);

            return Ok(registerResponse);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> LoginUser([FromBody] LoginRequest request, CancellationToken cancellationToken = default)
        {
            var loginResponse = await _authService.LoginAsync(request, cancellationToken);

            return Ok(loginResponse);
        }
    }
}
