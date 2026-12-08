using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorldMap.Application.Features.Accounts.Commands.ChangeAccountStatus;
using WorldMap.Application.Features.Accounts.Commands.DeleteAccount;
using WorldMap.Application.Features.Accounts.Commands.UpdateAccount;
using WorldMap.Application.Features.Accounts.Queries;
using WorldMap.Application.Features.Accounts.Queries.GetAll;
using WorldMap.Application.Features.Accounts.Queries.GetById;
using WorldMap.Application.Features.Auth.ChangeEmail.Managed;
using WorldMap.Application.Features.Auth.Register.Managed;

namespace WorldMap.Api.Controllers;

[ApiController]
[Authorize]
[Tags("Accounts")]
[Route("api/admin/accounts")]
public sealed class AdminAccountsController(
    IValidator<CreateManagedAccountCommand> validator,
    CreateManagedAccountHandler handler,
    IValidator<ChangeManagedEmailCommand> changeEmailValidator,
    ChangeManagedEmailHandler changeEmailHandler,
    ListAccountsHandler listAccountsHandler,
    GetAccountByIdHandler getAccountByIdHandler,
    IValidator<UpdateAccountCommand> updateAccountValidator,
    UpdateAccountHandler updateAccountHandler,
    IValidator<DeleteAccountCommand> deleteAccountValidator,
    DeleteAccountHandler deleteAccountHandler,
    IValidator<ChangeAccountStatusCommand> changeAccountStatusValidator,
    ChangeAccountStatusHandler changeAccountStatusHandler) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<ListAccountsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ListAccountsResponse>> ListAccounts(
        [FromQuery] ListAccountsQuery query,
        CancellationToken cancellationToken)
    {
        if (!TryGetActorId(out var actorAccountId))
        {
            return Unauthorized();
        }

        var response = await listAccountsHandler.HandleAsync(
            actorAccountId, query, cancellationToken);

        if (response is null)
        {
            return Forbid();
        }

        return Ok(response);
    }

    [HttpGet("{accountId:guid}")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> GetAccountById(
        [FromRoute] Guid accountId,
        CancellationToken cancellationToken,
        [FromQuery, EnumDataType(typeof(AccountInclude))]
        AccountInclude include = AccountInclude.None)
    {
        if (!TryGetActorId(out var actorAccountId))
        {
            return Unauthorized();
        }

        var result = await getAccountByIdHandler.HandleAsync(
            actorAccountId,
            new GetAccountByIdQuery(accountId, include),
            cancellationToken);

        if (result.Forbidden)
        {
            return Forbid();
        }

        if (result.Account is null)
        {
            return NotFound();
        }

        return Ok(result.Account);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateManagedAccountCommand command,
        CancellationToken cancellationToken)
    {
        if (!TryGetActorId(out var actorAccountId))
        {
            return Unauthorized();
        }

        command = command with
        {
            Email = command.Email?.Trim() ?? string.Empty,
            RoleKey = command.RoleKey?.Trim() ?? string.Empty
        };

        var validation = await validator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
        {
            return InvalidCommand(validation);
        }

        var result = await handler.HandleAsync(
            actorAccountId, command, cancellationToken);

        switch (result.Status)
        {
            case CreateManagedAccountStatus.Created:
                return StatusCode(StatusCodes.Status201Created, new
                {
                    accountId = result.AccountId,
                    roleKey = result.RoleKey,
                    verified = false
                });

            case CreateManagedAccountStatus.Forbidden:
                return Forbid();

            case CreateManagedAccountStatus.RoleUnavailable:
                ModelState.AddModelError(
                    nameof(command.RoleKey), "Select an available role.");

                return ValidationProblem(ModelState);

            case CreateManagedAccountStatus.EmailAlreadyExists:
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "An account with this email already exists.");

            default:
                throw new InvalidOperationException(
                    "Unexpected account creation result.");
        }
    }

    [HttpPut("{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateAccount(
        [FromRoute] Guid accountId,
        [FromBody] UpdateAccountRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetActorId(out var actorAccountId))
        {
            return Unauthorized();
        }

        var command = new UpdateAccountCommand(
            accountId,
            request.FullName?.Trim() ?? string.Empty);

        var validation = await updateAccountValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
        {
            return InvalidCommand(validation);
        }

        var response = await updateAccountHandler.HandleAsync(
            actorAccountId, command, cancellationToken);

        return response.Status switch
        {
            UpdateAccountStatus.Updated => NoContent(),
            UpdateAccountStatus.Forbidden => Forbid(),
            UpdateAccountStatus.NotFound => NotFound(),
            UpdateAccountStatus.Conflict => AccountChanged(),
            _ => throw new InvalidOperationException(
                "Unexpected account update result.")
        };
    }

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPatch("{accountId:guid}/email")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeEmail(
        [FromRoute] Guid accountId,
        [FromBody] ChangeManagedEmailCommand command,
        CancellationToken cancellationToken)
    {
        if (!TryGetActorId(out var actorAccountId))
        {
            return Unauthorized();
        }

        command = command with
        {
            NewEmail = command.NewEmail?.Trim() ?? string.Empty
        };

        var validation = await changeEmailValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
        {
            return InvalidCommand(validation);
        }

        var result = await changeEmailHandler.HandleAsync(
            actorAccountId, accountId, command, cancellationToken);

        return result switch
        {
            ChangeManagedEmailResult.Changed => NoContent(),
            ChangeManagedEmailResult.Forbidden => Forbid(),
            ChangeManagedEmailResult.AccountNotFound => NotFound(),
            ChangeManagedEmailResult.SameEmail => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Enter an email different from the current email."),
            ChangeManagedEmailResult.EmailAlreadyExists => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "The requested email is unavailable."),
            _ => throw new InvalidOperationException(
                "Unexpected email change result.")
        };
    }

    [HttpPatch("{accountId:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeAccountStatus(
        [FromRoute] Guid accountId,
        [FromBody] ChangeAccountStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetActorId(out var actorAccountId))
        {
            return Unauthorized();
        }

        var command = new ChangeAccountStatusCommand(accountId, request.IsActive);

        var validation = await changeAccountStatusValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
        {
            return InvalidCommand(validation);
        }

        var response = await changeAccountStatusHandler.HandleAsync(
            actorAccountId, command, cancellationToken);

        return response.Status switch
        {
            ChangeAccountStatusResult.Saved => NoContent(),
            ChangeAccountStatusResult.InvalidRequest => ValidationProblem(
                detail: "A valid account ID and status are required."),
            ChangeAccountStatusResult.Forbidden => Forbid(),
            ChangeAccountStatusResult.NotFound => NotFound(),
            ChangeAccountStatusResult.Conflict => AccountChanged(),
            _ => throw new InvalidOperationException(
                "Unexpected account status change result.")
        };
    }

    [HttpDelete("{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteAccount(
        [FromRoute] Guid accountId,
        CancellationToken cancellationToken)
    {
        if (!TryGetActorId(out var actorAccountId))
        {
            return Unauthorized();
        }

        var command = new DeleteAccountCommand(accountId);

        var validation = await deleteAccountValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
        {
            return InvalidCommand(validation);
        }

        var response = await deleteAccountHandler.HandleAsync(
            actorAccountId, command, cancellationToken);

        return response.Status switch
        {
            DeleteAccountStatus.Deleted => NoContent(),
            DeleteAccountStatus.Forbidden => Forbid(),
            DeleteAccountStatus.NotFound => NotFound(),
            DeleteAccountStatus.Conflict => AccountChanged(),
            _ => throw new InvalidOperationException(
                "Unexpected account deletion result.")
        };
    }

    private bool TryGetActorId(out Guid accountId) =>
        Guid.TryParse(User.FindFirst("sub")?.Value, out accountId) &&
        accountId != Guid.Empty;

    private IActionResult InvalidCommand(
        FluentValidation.Results.ValidationResult validation)
    {
        foreach (var error in validation.Errors)
        {
            ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }

        return ValidationProblem(ModelState);
    }

    private IActionResult AccountChanged() =>
        Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "The account changed during the request. Reload and retry.");
}

public sealed record UpdateAccountRequest(string? FullName);

public sealed record ChangeAccountStatusRequest(bool? IsActive);