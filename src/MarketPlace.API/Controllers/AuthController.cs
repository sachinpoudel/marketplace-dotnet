using MarketPlace.API.Handlers;
using MarketPlace.Application.Features.Auth.Command.Login;
using MarketPlace.Application.Features.Auth.Command.RefreshToken;
using MarketPlace.Application.Features.Auth.Command.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(ILogger<AuthController> _logger, IMediator _mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser(
        [FromBody] RegisterUserCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = await _mediator.Send(request, cancellationToken);
        if (result.IsFailure)
        {
            _logger.LogWarning("User registration failed. Code={Code} TraceId={TraceId}", result.Error!.Code, HttpContext.TraceIdentifier);
            return result.Error.ToActionResult(HttpContext);
        }

        return Ok(result.Value);
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginUser(
        [FromBody] LoginUserCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = await _mediator.Send(request, cancellationToken);
        if (result.IsFailure)
        {
            _logger.LogWarning("User login failed. Code={Code} TraceId={TraceId}", result.Error!.Code, HttpContext.TraceIdentifier);
            return result.Error.ToActionResult(HttpContext);
        }

        return Ok(result.Value);
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(
        [FromBody] RefreshTokenCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = await _mediator.Send(request, cancellationToken);
        if (result.IsFailure)
        {
            _logger.LogWarning("Token refresh failed. Code={Code} TraceId={TraceId}", result.Error!.Code, HttpContext.TraceIdentifier);
            return result.Error.ToActionResult(HttpContext);
        }

        return Ok(result.Value);
    }
}
