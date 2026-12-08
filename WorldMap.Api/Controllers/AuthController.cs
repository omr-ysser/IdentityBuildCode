using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WorldMap.Api.Authentication;
using WorldMap.Application.Features.Auth.Login;
using WorldMap.Application.Features.Auth.Logout;
using WorldMap.Application.Features.Auth.Refresh;
using WorldMap.Application.Features.Auth.Register.Public;
using WorldMap.Application.Features.Auth.Sessions;

namespace WorldMap.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    IValidator<RegisterCommand> registerValidator,
    RegisterHandler registerHandler,
    IValidator<LoginCommand> loginValidator,
    LoginHandler loginHandler,
    RefreshHandler refreshHandler,
    LogoutHandler logoutHandler) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterCommand command,
        CancellationToken cancellationToken)
    {
        command = command with
        {
            Email = command.Email?.Trim() ?? string.Empty
        };

        var validation = await registerValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
            {
                ModelState.AddModelError(
                    error.PropertyName, error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        var result = await registerHandler.HandleAsync(
            command, cancellationToken);

        return result switch
        {
            RegisterResult.Created or RegisterResult.EmailAlreadyExists =>
                Accepted(new { message = "Registration request received." }),

            RegisterResult.MemberRoleMissing => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Registration is temporarily unavailable."),

            _ => throw new InvalidOperationException(
                "Unexpected registration result.")
        };
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [EnableRateLimiting(WorldMapAuthentication.LoginRateLimit)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<TokenResponse>> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken)
    {
        command = command with
        {
            Email = command.Email?.Trim() ?? string.Empty
        };

        var validation = await loginValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
            {
                ModelState.AddModelError(
                    error.PropertyName, error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        var grant = await loginHandler.HandleAsync(
            command, cancellationToken);

        if (grant is null)
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Invalid email or password.");
        }

        return Ok(CreateTokenResponse(grant));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    [Consumes("application/json")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponse>> Refresh(
        [FromBody] RefreshCommand command,
        CancellationToken cancellationToken)
    {
        var grant = await refreshHandler.HandleAsync(
            command, cancellationToken);

        if (grant is null)
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Refresh token is invalid or expired.");
        }

        return Ok(CreateTokenResponse(grant));
    }

    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId) ||
            !Guid.TryParse(User.FindFirst("sid")?.Value, out var sessionId) ||
            accountId == Guid.Empty ||
            sessionId == Guid.Empty)
        {
            return Unauthorized();
        }

        await logoutHandler.HandleAsync(
            new LogoutCommand(accountId, sessionId),
            cancellationToken);

        return NoContent();
    }

    private static TokenResponse CreateTokenResponse(AuthGrant grant)
    {
        var response = grant.Response;

        return new TokenResponse(
            response.AccountId,
            response.Email,
            response.Verified,
            response.Roles,
            response.Permissions,
            response.TokenType,
            response.AccessToken,
            response.ExpiresAtUtc,
            grant.RefreshToken,
            grant.SessionExpiresAtUtc);
    }
}