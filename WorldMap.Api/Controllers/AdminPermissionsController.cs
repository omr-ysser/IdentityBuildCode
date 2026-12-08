using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Features.Permissions.Commands.Create;
using WorldMap.Application.Features.Permissions.Commands.Restore;
using WorldMap.Application.Features.Permissions.Commands.Update;
using WorldMap.Application.Features.Permissions.Delete;
using WorldMap.Application.Features.Permissions.Queries;
using WorldMap.Application.Features.Permissions.Queries.GetAll;
using WorldMap.Application.Features.Permissions.Queries.GetById;
using WorldMap.Application.Features.Roles.Commands.CreateRole;

namespace WorldMap.Api.Controllers;

[ApiController]
[Authorize(Roles = CreateRoleHandler.SuperAdminRoleKey)]
[Tags("Permissions")]
[Route("api/admin/permissions")]
public sealed class AdminPermissionsController(
    CreatePermissionHandler createHandler,
    DeletePermissionHandler deleteHandler,
    UpdatePermissionHandler updateHandler,
    RestorePermissionHandler restoreHandler,
    GetAllPermissionsHandler getAllPermissionsHandler,
    GetPermissionByIdHandler getPermissionByIdHandler,
    IValidator<CreatePermissionCommand> createValidator,
    IValidator<DeletePermissionCommand> deleteValidator,
    IValidator<UpdatePermissionCommand> updateValidator,
    IValidator<RestorePermissionCommand> restoreValidator,
    IValidator<GetAllPermissionsQuery> getAllPermissionsValidator,
    IAppDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<GetAllPermissionsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetAllPermissionsQuery query,
        CancellationToken cancellationToken)
    {
        if (!await HasCurrentSuperAdminRoleAsync(cancellationToken))
            return Forbid();

        var validation = await getAllPermissionsValidator.ValidateAsync(
            query, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        var response = await getAllPermissionsHandler.HandleAsync(
            query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{permissionId:guid}")]
    [ProducesResponseType<PermissionDetailsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromRoute] Guid permissionId,
        CancellationToken cancellationToken,
        [FromQuery] bool includeDeleted = false)
    {
        if (!await HasCurrentSuperAdminRoleAsync(cancellationToken))
            return Forbid();

        if (permissionId == Guid.Empty)
        {
            ModelState.AddModelError(
                nameof(permissionId),
                "Permission ID must not be empty.");

            return ValidationProblem(ModelState);
        }

        var query = new GetPermissionByIdQuery(permissionId, includeDeleted);
        var permission = await getPermissionByIdHandler.HandleAsync(
            query, cancellationToken);

        if (permission is null)
            return NotFound();

        return Ok(permission);
    }

    [HttpPost]
    [ProducesResponseType<CreatePermissionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreatePermissionCommand request,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var actorAccountId))
            return Unauthorized();

        var command = new CreatePermissionCommand(
            request.Key?.Trim() ?? string.Empty,
            request.Name?.Trim() ?? string.Empty);

        var validation = await createValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        var result = await createHandler.HandleAsync(
            actorAccountId, command, cancellationToken);

        return result.Status switch
        {
            CreatePermissionStatus.Created => StatusCode(
                StatusCodes.Status201Created, result.Permission),

            CreatePermissionStatus.Forbidden => Forbid(),

            CreatePermissionStatus.AlreadyExists => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "A permission with this key already exists."),

            _ => throw new InvalidOperationException(
                "Unexpected permission creation result.")
        };
    }

    [HttpPut("{permissionId:guid}")]
    [ProducesResponseType<UpdatePermissionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] Guid permissionId,
        [FromBody] UpdatePermissionRequest request,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var actorAccountId))
            return Unauthorized();

        var command = new UpdatePermissionCommand(
            permissionId,
            request.Name?.Trim() ?? string.Empty);

        var validation = await updateValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        var result = await updateHandler.HandleAsync(
            actorAccountId, command, cancellationToken);

        return result.Status switch
        {
            UpdatePermissionStatus.Updated => Ok(result.Permission),
            UpdatePermissionStatus.Forbidden => Forbid(),
            UpdatePermissionStatus.NotFound => NotFound(),

            _ => throw new InvalidOperationException(
                "Unexpected permission update result.")
        };
    }

    [HttpDelete("{permissionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid permissionId,
        CancellationToken cancellationToken)
    {
        if (!await HasCurrentSuperAdminRoleAsync(cancellationToken))
            return Forbid();

        var command = new DeletePermissionCommand(permissionId);

        var validation = await deleteValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        var result = await deleteHandler.HandleAsync(
            command, cancellationToken);

        return result.Status switch
        {
            DeletePermissionStatus.Deleted => NoContent(),
            DeletePermissionStatus.NotFound => NotFound(),

            DeletePermissionStatus.Protected => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Built-in permissions cannot be deleted."),

            _ => throw new InvalidOperationException(
                "Unexpected permission deletion result.")
        };
    }

    [HttpPatch("{permissionId:guid}/restore")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Restore(
        [FromRoute] Guid permissionId,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var actorAccountId))
            return Unauthorized();

        var command = new RestorePermissionCommand(permissionId);

        var validation = await restoreValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        var result = await restoreHandler.HandleAsync(
            actorAccountId, command, cancellationToken);

        return result.Status switch
        {
            RestorePermissionStatus.Restored or
            RestorePermissionStatus.AlreadyActive => NoContent(),

            RestorePermissionStatus.Forbidden => Forbid(),
            RestorePermissionStatus.NotFound => NotFound(),

            _ => throw new InvalidOperationException(
                "Unexpected permission restore result.")
        };
    }

    private async Task<bool> HasCurrentSuperAdminRoleAsync(
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var accountId))
            return false;

        return await (
            from account in db.Accounts
            join membership in db.AccountRoles
                on account.Id equals membership.AccountId
            join role in db.Roles
                on membership.RoleId equals role.Id
            where account.Id == accountId
                && account.Enabled
                && role.Key == CreateRoleHandler.SuperAdminRoleKey
            select account.Id)
            .AnyAsync(cancellationToken);
    }
}

public sealed record UpdatePermissionRequest(string? Name);