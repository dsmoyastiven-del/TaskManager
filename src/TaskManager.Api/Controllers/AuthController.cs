using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Features.Auth.Login;
using TaskManager.Application.Features.Users.GetCurrentUser;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Api.Controllers;

/// <summary>
/// El controller no contiene lógica de negocio: solo traduce HTTP a comandos/queries
/// y los envía al <see cref="IDispatcher"/>.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IDispatcher _dispatcher;

    public AuthController(IDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        var result = await _dispatcher.SendAsync(command, cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : Unauthorized(new { message = result.Error });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var username = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(username))
        {
            return Unauthorized();
        }

        var userDto = await _dispatcher.QueryAsync(new GetCurrentUserQuery(username), cancellationToken);
        return Ok(userDto);
    }
}
