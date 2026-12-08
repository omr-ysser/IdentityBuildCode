using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WorldMap.Api.Authentication;
using WorldMap.Application.Features.Auth.ChangePassword;

namespace WorldMap.Api.Controllers;

[ApiController]
[Authorize]
[Tags("Auth")]
[Route("api/auth/password")]
public sealed class PasswordChangeController(
    IValidator<ChangePasswordCommand> validator,
    ChangePasswordHandler handler) : ControllerBase
{
    [HttpPost("change")]
    [EnableRateLimiting(WorldMapAuthentication.LoginRateLimit)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordCommand command,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId) ||
            accountId == Guid.Empty)
        {
            return Unauthorized();
        }

        var validation = await validator.ValidateAsync(command, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        var result = await handler.HandleAsync(
            accountId, command, cancellationToken);

        switch (result)
        {
            case ChangePasswordResult.Changed:
                return NoContent();

            case ChangePasswordResult.AccountUnavailable:
                return Unauthorized();

            case ChangePasswordResult.InvalidCurrentPassword:
                ModelState.AddModelError(
                    nameof(command.CurrentPassword),
                    "The current password is incorrect.");

                return ValidationProblem(ModelState);

            case ChangePasswordResult.CredentialsChanged:
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Account credentials changed. Sign in again and retry.");

            default:
                throw new InvalidOperationException(
                    "Unexpected password change result.");
        }
    }
}
