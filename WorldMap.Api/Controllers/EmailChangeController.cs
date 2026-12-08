using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WorldMap.Api.Authentication;
using WorldMap.Application.Features.Auth.ChangeEmail;

namespace WorldMap.Api.Controllers;

[ApiController]
[Authorize(Roles = "Member")]
[Tags("Auth")]
[Route("api/auth/email/change")]
public sealed class EmailChangeController(
    IValidator<RequestEmailChangeCommand> validator,
    RequestEmailChangeHandler handler) : ControllerBase
{
    [HttpPost("request")]
    [EnableRateLimiting(WorldMapAuthentication.LoginRateLimit)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> ChangeEmail(
        [FromBody] RequestEmailChangeCommand command,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId) ||
            accountId == Guid.Empty)
        {
            return Unauthorized();
        }

        command = command with
        {
            NewEmail = command.NewEmail?.Trim() ?? string.Empty
        };

        var validation = await validator.ValidateAsync(
            command, cancellationToken);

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
            case ChangeEmailResult.Success:
                return NoContent();

            case ChangeEmailResult.InvalidCredentials:
                ModelState.AddModelError(
                    nameof(command.CurrentPassword),
                    "The current password is incorrect or the account is unavailable.");

                return ValidationProblem(ModelState);

            case ChangeEmailResult.Forbidden:
                return Forbid();

            case ChangeEmailResult.SameEmail:
                ModelState.AddModelError(
                    nameof(command.NewEmail),
                    "Enter an email different from your current email.");

                return ValidationProblem(ModelState);

            case ChangeEmailResult.EmailAlreadyExists:
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "The requested email is unavailable.");

            default:
                throw new InvalidOperationException(
                    "Unexpected email change result.");
        }
    }
}