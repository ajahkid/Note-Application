using Microsoft.AspNetCore.Mvc;
using Milestone05_WebAPI.Dtos;
using Milestone05_WebAPI.Services;

namespace Milestone05_WebAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        AuthResult result = await _authService.RegisterAsync(request);
        if (result.Status == AuthStatus.Conflict)
        {
            return Conflict(new { errors = result.Errors });
        }

        if (result.Status == AuthStatus.Invalid)
        {
            return BadRequest(new { errors = result.Errors });
        }

        return StatusCode(StatusCodes.Status201Created, result.Response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        AuthResult result = await _authService.LoginAsync(request);
        if (result.Status == AuthStatus.Unauthorized)
        {
            return Unauthorized(new { message = "Username or password is incorrect." });
        }

        return Ok(result.Response);
    }
}
