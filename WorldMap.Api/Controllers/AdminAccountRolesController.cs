using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorldMap.Application.Features.AccountRoles.Commands.AddAccountRole;
using WorldMap.Application.Features.AccountRoles.Commands.AssignAccountRole;
using WorldMap.Application.Features.AccountRoles.Commands.RemoveAccountRoles;
using WorldMap.Application.Features.AccountRoles.Commands.ReplaceAccountRoles;
using WorldMap.Application.Features.AccountRoles.Commands.RestoreAccountRoles;
using WorldMap.Application.Features.AccountRoles.Commands.UpdateAccountRoles;
using WorldMap.Application.Features.AccountRoles.Queries.GetAccountRoles;
using WorldMap.Application.Features.AccountRoles.Queries.GetAccountsByRole;
using WorldMap.Application.Features.AccountRoles.Queries.GetAllAccountRoles;

namespace WorldMap.Api.Controllers;

[ApiController]
[Authorize]
[Tags("AccountRoles")]
[Route("api/admin/accounts/{accountId:guid}/roles")]
public sealed class AdminAccountRolesController(
    AssignAccountRoleHandler assignHandler,
    IValidator<AssignAccountRoleCommand> assignValidator,
    AddAccountRoleHandler addHandler,
    IValidator<AddAccountRoleCommand> addValidator,
    UpdateAccountRolesHandler updateHandler,
    IValidator<UpdateAccountRolesCommand> updateValidator,
    RemoveAccountRolesHandler removeHandler,
    IValidator<RemoveAccountRolesCommand> removeValidator,
    GetAccountRolesHandler getAccountRolesHandler,
    IValidator<GetAccountRolesQuery> getAccountRolesValidator,
    ReplaceAccountRolesHandler replaceHandler,
    IValidator<ReplaceAccountRolesCommand> replaceValidator,
    RestoreAccountRolesHandler restoreHandler,
    IValidator<RestoreAccountRolesCommand> restoreValidator,
    GetAccountsByRoleHandler getAccountsByRoleHandler,
    IValidator<GetAccountsByRoleQuery> getAccountsByRoleValidator,
    GetAllAccountRolesHandler getAllAccountRolesHandler,
    IValidator<GetAllAccountRolesQuery> getAllAccountRolesValidator) : ControllerBase
{
    [HttpGet("/api/admin/account-roles")]
    [ProducesResponseType<GetAllAccountRolesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> GetAllAccountRoles(
        [FromQuery] GetAllAccountRolesQuery query,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            query,
            getAllAccountRolesValidator,
            getAllAccountRolesHandler.HandleAsync,
            MapGetAllAccountRolesResponse,
            cancellationToken);

    [HttpGet]
    [ProducesResponseType<GetAccountRolesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetAccountRoles(
        [FromRoute] Guid accountId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new GetAccountRolesQuery(accountId),
            getAccountRolesValidator,
            getAccountRolesHandler.HandleAsync,
            MapGetAccountRolesResult,
            cancellationToken);

    [HttpGet("deleted")]
    [ProducesResponseType<GetAccountRolesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetDeletedAccountRoles(
        [FromRoute] Guid accountId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new GetAccountRolesQuery(accountId, DeletedOnly: true),
            getAccountRolesValidator,
            getAccountRolesHandler.HandleAsync,
            MapGetAccountRolesResult,
            cancellationToken);

    [HttpGet("/api/admin/roles/{roleId:guid}/accounts")]
    [ProducesResponseType<GetAccountsByRoleResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetAccountsByRole(
        [FromRoute] Guid roleId,
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20) =>
        ExecuteAsync(
            new GetAccountsByRoleQuery(roleId, page, pageSize),
            getAccountsByRoleValidator,
            getAccountsByRoleHandler.HandleAsync,
            MapGetAccountsByRoleResult,
            cancellationToken);

    [HttpPost("assign")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Assign(
        [FromRoute] Guid accountId,
        [FromBody] AssignAccountRoleRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new AssignAccountRoleCommand(accountId, request.RoleId),
            assignValidator,
            assignHandler.HandleAsync,
            MapAssignResult,
            cancellationToken);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Add(
        [FromRoute] Guid accountId,
        [FromBody] AddAccountRoleRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new AddAccountRoleCommand(accountId, request.RoleId),
            addValidator,
            addHandler.HandleAsync,
            MapAddResult,
            cancellationToken);

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Update(
        [FromRoute] Guid accountId,
        [FromBody] UpdateAccountRolesRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new UpdateAccountRolesCommand(
                accountId,
                request.RoleIds ?? Array.Empty<Guid>()),
            updateValidator,
            updateHandler.HandleAsync,
            MapUpdateResult,
            cancellationToken);

    [HttpPatch]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> ReplaceRoles(
        [FromRoute] Guid accountId,
        [FromBody] ReplaceAccountRolesRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new ReplaceAccountRolesCommand(
                accountId,
                request.Replacements ?? Array.Empty<AccountRoleReplacement?>()),
            replaceValidator,
            replaceHandler.HandleAsync,
            MapReplaceRolesResult,
            cancellationToken);

    [HttpPatch("restore")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Restore(
        [FromRoute] Guid accountId,
        [FromBody] RestoreAccountRolesRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new RestoreAccountRolesCommand(
                accountId,
                request.RoleIds ?? Array.Empty<Guid>()),
            restoreValidator,
            restoreHandler.HandleAsync,
            MapRestoreResult,
            cancellationToken);

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Remove(
        [FromRoute] Guid accountId,
        [FromBody] RemoveAccountRolesRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new RemoveAccountRolesCommand(
                accountId,
                request.RoleIds ?? Array.Empty<Guid>()),
            removeValidator,
            removeHandler.HandleAsync,
            MapRemoveResult,
            cancellationToken);

    private async Task<IActionResult> ExecuteAsync<TRequest, TResult>(
        TRequest request,
        IValidator<TRequest> validator,
        Func<Guid, TRequest, CancellationToken, Task<TResult>> execute,
        Func<TResult, IActionResult> mapResult,
        CancellationToken cancellationToken)
    {
        var subject = User.FindFirstValue("sub")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(subject, out var actorAccountId))
            return Unauthorized();

        var validation = await validator.ValidateAsync(request, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        var result = await execute(actorAccountId, request, cancellationToken);

        return mapResult(result);
    }

    private IActionResult MapGetAllAccountRolesResponse(
        GetAllAccountRolesResponse? response)
    {
        if (response is null)
            return Forbid();

        return Ok(response);
    }

    private IActionResult MapGetAccountRolesResult(GetAccountRolesResult result) =>
        result.Status switch
        {
            GetAccountRolesStatus.Success => Ok(result.Response),
            GetAccountRolesStatus.Forbidden => Forbid(),
            GetAccountRolesStatus.AccountNotFound => AccountNotFound(),

            _ => throw new InvalidOperationException(
                "Unexpected account roles query result.")
        };

    private IActionResult MapGetAccountsByRoleResult(GetAccountsByRoleResult result) =>
        result.Status switch
        {
            GetAccountsByRoleStatus.Success => Ok(result.Response),
            GetAccountsByRoleStatus.Forbidden => Forbid(),

            GetAccountsByRoleStatus.RoleNotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Active role not found."),

            _ => throw new InvalidOperationException(
                "Unexpected accounts by role query result.")
        };

    private IActionResult MapAssignResult(AssignAccountRoleResult result) =>
        result switch
        {
            AssignAccountRoleResult.Success => NoContent(),
            AssignAccountRoleResult.Forbidden => Forbid(),
            AssignAccountRoleResult.AccountNotFound => AccountNotFound(),

            AssignAccountRoleResult.RoleNotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Active role not found."),

            AssignAccountRoleResult.AccountAlreadyHasRoles => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "The account already has an active role."),

            AssignAccountRoleResult.ConcurrentChange => RoleChangeConflict(),

            _ => throw new InvalidOperationException(
                "Unexpected role assignment result.")
        };

    private IActionResult MapAddResult(AddAccountRoleResult result) =>
        result switch
        {
            AddAccountRoleResult.Success => NoContent(),
            AddAccountRoleResult.Forbidden => Forbid(),
            AddAccountRoleResult.AccountNotFound => AccountNotFound(),

            AddAccountRoleResult.RoleNotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Active role not found."),

            AddAccountRoleResult.AccountHasNoRoles => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Assign the account's first role before adding another."),

            AddAccountRoleResult.ConcurrentChange => RoleChangeConflict(),

            _ => throw new InvalidOperationException(
                "Unexpected role addition result.")
        };

    private IActionResult MapUpdateResult(UpdateAccountRolesResult result) =>
        result switch
        {
            UpdateAccountRolesResult.Success => NoContent(),
            UpdateAccountRolesResult.Forbidden => Forbid(),
            UpdateAccountRolesResult.AccountNotFound => AccountNotFound(),

            UpdateAccountRolesResult.RoleNotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "One or more requested roles are unavailable."),

            UpdateAccountRolesResult.ConcurrentChange => RoleChangeConflict(),

            _ => throw new InvalidOperationException(
                "Unexpected account role update result.")
        };

    private IActionResult MapReplaceRolesResult(ReplaceAccountRolesResult result) =>
        result switch
        {
            ReplaceAccountRolesResult.Success => NoContent(),
            ReplaceAccountRolesResult.Forbidden => Forbid(),
            ReplaceAccountRolesResult.AccountNotFound => AccountNotFound(),

            ReplaceAccountRolesResult.OldRoleNotAssigned => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "One or more old roles are no longer assigned to the account."),

            ReplaceAccountRolesResult.NewRoleNotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "One or more new roles are unavailable."),

            ReplaceAccountRolesResult.NewRoleAlreadyAssigned => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "A new role is already assigned and is not being replaced."),

            ReplaceAccountRolesResult.ConcurrentChange => RoleChangeConflict(),

            _ => throw new InvalidOperationException(
                "Unexpected account role replacement result.")
        };

    private IActionResult MapRestoreResult(RestoreAccountRolesResult result) =>
        result switch
        {
            RestoreAccountRolesResult.Success => NoContent(),
            RestoreAccountRolesResult.Forbidden => Forbid(),
            RestoreAccountRolesResult.AccountNotFound => AccountNotFound(),

            RestoreAccountRolesResult.MembershipNotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "One or more role assignments were not found for this account."),

            RestoreAccountRolesResult.RoleUnavailable => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "One or more role definitions are inactive.",
                detail: "Restore the role definition before restoring its assignment."),

            RestoreAccountRolesResult.ConcurrentChange => RoleChangeConflict(),

            _ => throw new InvalidOperationException(
                "Unexpected account role restore result.")
        };

    private IActionResult MapRemoveResult(RemoveAccountRolesResult result) =>
        result switch
        {
            RemoveAccountRolesResult.Success => NoContent(),
            RemoveAccountRolesResult.Forbidden => Forbid(),
            RemoveAccountRolesResult.AccountNotFound => AccountNotFound(),

            RemoveAccountRolesResult.LastActiveRole => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "The account must retain at least one active role."),

            RemoveAccountRolesResult.ConcurrentChange => RoleChangeConflict(),

            _ => throw new InvalidOperationException(
                "Unexpected account role removal result.")
        };

    private IActionResult AccountNotFound() =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Account not found.");

    private IActionResult RoleChangeConflict() =>
        Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "The account's roles changed during the request.");
}