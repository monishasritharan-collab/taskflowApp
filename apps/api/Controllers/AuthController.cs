using api.Application.Auth;
using api.Application.Auth.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/auth")]

public sealed class AuthController : ControllerBase
{

    private readonly IAuthService _authService;

    public AuthController(IAuthService auth)
    {
        _authService = auth;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserResponse>> Register([FromBody] UserRequest request, CancellationToken ct)
    {
        try
        {
            var result = await _authService.UserregisterAsync(request, ct);
            return CreatedAtAction(nameof(Register), new { id = result.UserId }, result);
        }
        catch (InvalidOperationException ex) when (ex.Message == "EMAIL_ALREADY_EXISTS")
        {
            // 409 Conflict is correct for unique email violation
            return Conflict(new { message = "Email already exists" });
        }
    }
}
