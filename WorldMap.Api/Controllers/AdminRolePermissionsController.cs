using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorldMap.Application.Features.RolePermissions.Commands.AddRolePermissions;
using WorldMap.Application.Features.RolePermissions.Commands.AssignRolePermissions;
using WorldMap.Application.Features.RolePermissions.Commands.RemoveRolePermissions;
using WorldMap.Application.Features.RolePermissions.Commands.ReplaceRolePermissions;
using WorldMap.Application.Features.RolePermissions.Commands.RestoreRolePermissions;
using WorldMap.Application.Features.RolePermissions.Commands.UpdateRolePermissions;
using WorldMap.Application.Features.RolePermissions.Queries.GetAllRolePermissions;
using WorldMap.Application.Features.RolePermissions.Queries.GetDeletedRolePermissions;
using WorldMap.Application.Features.RolePermissions.Queries.GetRolePermissions;
using WorldMap.Application.Features.RolePermissions.Queries.GetRolesByPermission;

namespace WorldMap.Api.Controllers;

[ApiController]
[Authorize]
[Tags("RolePermissions")]
[Route("api/admin/roles/{roleId:guid}/permissions")]
public sealed class AdminRolePermissionsController(
    AssignRolePermissionsHandler assignHandler,
    IValidator<AssignRolePermissionsCommand> assignValidator,
    AddRolePermissionsHandler addHandler,
    IValidator<AddRolePermissionsCommand> addValidator,
    GetRolePermissionsHandler getHandler,
    IValidator<GetRolePermissionsQuery> getValidator,
    UpdateRolePermissionsHandler updateHandler,
    IValidator<UpdateRolePermissionsCommand> updateValidator,
    ReplaceRolePermissionsHandler replaceHandler,
    IValidator<ReplaceRolePermissionsCommand> replaceValidator,
    RemoveRolePermissionsHandler removeHandler,
    IValidator<RemoveRolePermissionsCommand> removeValidator,
    GetDeletedRolePermissionsHandler getDeletedHandler,
    IValidator<GetDeletedRolePermissionsQuery> getDeletedValidator,
    RestoreRolePermissionsHandler restoreHandler,
    IValidator<RestoreRolePermissionsCommand> restoreValidator,
    GetRolesByPermissionHandler getRolesByPermissionHandler,
    IValidator<GetRolesByPermissionQuery> getRolesByPermissionValidator,
    GetAllRolePermissionsHandler getAllHandler,
    IValidator<GetAllRolePermissionsQuery> getAllValidator) : ControllerBase
{
    [HttpGet("/api/admin/role-permissions")]
    [ProducesResponseType<GetAllRolePermissionsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> GetAll(
        [FromQuery] GetAllRolePermissionsRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new GetAllRolePermissionsQuery(
                request.Search,
                request.RoleSearch,
                request.PermissionSearch,
                request.PermissionId,
                request.CreatedFromUtc,
                request.CreatedToUtc,
                request.Page,
                request.PageSize,
                request.SortBy,
                request.SortDirection),
            getAllValidator,
            getAllHandler.HandleAsync,
            MapGetAllResult,
            cancellationToken);

    [HttpGet]
    [ProducesResponseType<GetRolePermissionsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Get(
        [FromRoute] Guid roleId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new GetRolePermissionsQuery(roleId),
            getValidator,
            getHandler.HandleAsync,
            MapGetResult,
            cancellationToken);

    [HttpGet("deleted")]
    [ProducesResponseType<GetDeletedRolePermissionsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetDeleted(
        [FromRoute] Guid roleId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new GetDeletedRolePermissionsQuery(roleId),
            getDeletedValidator,
            getDeletedHandler.HandleAsync,
            MapGetDeletedResult,
            cancellationToken);

    [HttpGet("/api/admin/permissions/{permissionId:guid}/roles")]
    [ProducesResponseType<GetRolesByPermissionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetRolesByPermission(
        [FromRoute] Guid permissionId,
        [FromQuery] GetRolesByPermissionRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new GetRolesByPermissionQuery(
                permissionId,
                request.Page,
                request.PageSize),
            getRolesByPermissionValidator,
            getRolesByPermissionHandler.HandleAsync,
            MapGetRolesByPermissionResult,
            cancellationToken);

    [HttpPost("assign")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Assign(
        [FromRoute] Guid roleId,
        [FromBody] AssignRolePermissionsRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new AssignRolePermissionsCommand(
                roleId,
                request.PermissionIds ?? Array.Empty<Guid>()),
            assignValidator,
            assignHandler.HandleAsync,
            MapAssignResult,
            cancellationToken);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Add(
        [FromRoute] Guid roleId,
        [FromBody] AddRolePermissionsRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new AddRolePermissionsCommand(
                roleId,
                request.PermissionIds ?? Array.Empty<Guid>()),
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
        [FromRoute] Guid roleId,
        [FromBody] UpdateRolePermissionsRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new UpdateRolePermissionsCommand(roleId, request.PermissionIds),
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
    public Task<IActionResult> Replace(
        [FromRoute] Guid roleId,
        [FromBody] ReplaceRolePermissionsRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new ReplaceRolePermissionsCommand(
                roleId,
                request.Replacements?.Select(item =>
                    new RolePermissionReplacement(
                        item?.OldPermissionId ?? Guid.Empty,
                        item?.NewPermissionId ?? Guid.Empty))
                    .ToArray() ?? Array.Empty<RolePermissionReplacement>()),
            replaceValidator,
            replaceHandler.HandleAsync,
            MapReplaceResult,
            cancellationToken);

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Remove(
        [FromRoute] Guid roleId,
        [FromBody] RemoveRolePermissionsRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new RemoveRolePermissionsCommand(
                roleId,
                request.PermissionIds ?? Array.Empty<Guid>()),
            removeValidator,
            removeHandler.HandleAsync,
            MapRemoveResult,
            cancellationToken);

    [HttpPatch("restore")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Restore(
        [FromRoute] Guid roleId,
        [FromBody] RestoreRolePermissionsRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new RestoreRolePermissionsCommand(
                roleId,
                request.PermissionIds ?? Array.Empty<Guid>()),
            restoreValidator,
            restoreHandler.HandleAsync,
            MapRestoreResult,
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

        if (!Guid.TryParse(subject, out var actorAccountId)
            || actorAccountId == Guid.Empty)
        {
            return Unauthorized();
        }

        var validation = await validator.ValidateAsync(
            request,
            cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        var result = await execute(actorAccountId, request, cancellationToken);

        return mapResult(result);
    }

    private IActionResult MapGetAllResult(GetAllRolePermissionsResult result) =>
        result.Status switch
        {
            GetAllRolePermissionsStatus.Success when result.Response is not null =>
                Ok(result.Response),

            GetAllRolePermissionsStatus.Forbidden => Forbid(),

            _ => throw new InvalidOperationException(
                "Unexpected get all role permissions result.")
        };

    private IActionResult MapGetResult(GetRolePermissionsResult result) =>
        result.Status switch
        {
            GetRolePermissionsStatus.Success when result.Response is not null =>
                Ok(result.Response),

            GetRolePermissionsStatus.Forbidden => Forbid(),
            GetRolePermissionsStatus.RoleNotFound => ActiveRoleNotFound(),

            _ => throw new InvalidOperationException(
                "Unexpected get role permissions result.")
        };

    private IActionResult MapGetDeletedResult(
        GetDeletedRolePermissionsResult result) =>
        result.Status switch
        {
            GetDeletedRolePermissionsStatus.Success when result.Response is not null =>
                Ok(result.Response),

            GetDeletedRolePermissionsStatus.Forbidden => Forbid(),
            GetDeletedRolePermissionsStatus.RoleNotFound => ActiveRoleNotFound(),

            _ => throw new InvalidOperationException(
                "Unexpected get deleted role permissions result.")
        };

    private IActionResult MapGetRolesByPermissionResult(
        GetRolesByPermissionResult result) =>
        result.Status switch
        {
            GetRolesByPermissionStatus.Success when result.Response is not null =>
                Ok(result.Response),

            GetRolesByPermissionStatus.Forbidden => Forbid(),

            GetRolesByPermissionStatus.PermissionNotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Active permission not found."),

            _ => throw new InvalidOperationException(
                "Unexpected get roles by permission result.")
        };

    private IActionResult MapAssignResult(AssignRolePermissionsResult result) =>
        result switch
        {
            AssignRolePermissionsResult.Success => NoContent(),
            AssignRolePermissionsResult.Forbidden => Forbid(),
            AssignRolePermissionsResult.RoleNotFound => ActiveRoleNotFound(),
            AssignRolePermissionsResult.PermissionsNotFound =>
                ActivePermissionsNotFound(),

            AssignRolePermissionsResult.RoleAlreadyHasPermissions => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "The role already has active permission assignments."),

            AssignRolePermissionsResult.ConcurrentChange => ConcurrentChange(),

            _ => throw new InvalidOperationException(
                "Unexpected assign role permissions result.")
        };

    private IActionResult MapAddResult(AddRolePermissionsResult result) =>
        result switch
        {
            AddRolePermissionsResult.Success => NoContent(),
            AddRolePermissionsResult.Forbidden => Forbid(),
            AddRolePermissionsResult.RoleNotFound => ActiveRoleNotFound(),
            AddRolePermissionsResult.PermissionsNotFound =>
                ActivePermissionsNotFound(),

            AddRolePermissionsResult.ConcurrentChange => ConcurrentChange(),

            _ => throw new InvalidOperationException(
                "Unexpected add role permissions result.")
        };

    private IActionResult MapUpdateResult(UpdateRolePermissionsResult result) =>
        result switch
        {
            UpdateRolePermissionsResult.Success => NoContent(),
            UpdateRolePermissionsResult.Forbidden => Forbid(),
            UpdateRolePermissionsResult.RoleNotFound => ActiveRoleNotFound(),
            UpdateRolePermissionsResult.PermissionsNotFound =>
                ActivePermissionsNotFound(),

            UpdateRolePermissionsResult.ConcurrentChange => ConcurrentChange(),

            _ => throw new InvalidOperationException(
                "Unexpected update role permissions result.")
        };

    private IActionResult MapReplaceResult(ReplaceRolePermissionsResult result) =>
        result switch
        {
            ReplaceRolePermissionsResult.Success => NoContent(),
            ReplaceRolePermissionsResult.Forbidden => Forbid(),
            ReplaceRolePermissionsResult.RoleNotFound => ActiveRoleNotFound(),
            ReplaceRolePermissionsResult.PermissionsNotFound =>
                ActivePermissionsNotFound(),

            ReplaceRolePermissionsResult.SourceAssignmentNotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "One or more source permissions are not actively assigned to this role."),

            ReplaceRolePermissionsResult.TargetAlreadyAssigned => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "One or more replacement permissions are already assigned to this role."),

            ReplaceRolePermissionsResult.ConcurrentChange => ConcurrentChange(),

            _ => throw new InvalidOperationException(
                "Unexpected replace role permissions result.")
        };

    private IActionResult MapRemoveResult(RemoveRolePermissionsResult result) =>
        result switch
        {
            RemoveRolePermissionsResult.Success => NoContent(),
            RemoveRolePermissionsResult.Forbidden => Forbid(),
            RemoveRolePermissionsResult.RoleNotFound => ActiveRoleNotFound(),
            RemoveRolePermissionsResult.PermissionsNotFound =>
                ActivePermissionsNotFound(),

            RemoveRolePermissionsResult.AssignmentNotFound => AssignmentNotFound(),
            RemoveRolePermissionsResult.ConcurrentChange => ConcurrentChange(),

            _ => throw new InvalidOperationException(
                "Unexpected remove role permissions result.")
        };

    private IActionResult MapRestoreResult(RestoreRolePermissionsResult result) =>
        result switch
        {
            RestoreRolePermissionsResult.Success => NoContent(),
            RestoreRolePermissionsResult.Forbidden => Forbid(),
            RestoreRolePermissionsResult.RoleNotFound => ActiveRoleNotFound(),
            RestoreRolePermissionsResult.PermissionsNotFound =>
                ActivePermissionsNotFound(),

            RestoreRolePermissionsResult.AssignmentNotFound => AssignmentNotFound(),
            RestoreRolePermissionsResult.ConcurrentChange => ConcurrentChange(),

            _ => throw new InvalidOperationException(
                "Unexpected restore role permissions result.")
        };

    private IActionResult ActiveRoleNotFound() =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Active role not found.");

    private IActionResult ActivePermissionsNotFound() =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "One or more active permissions were not found.");

    private IActionResult AssignmentNotFound() =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "One or more permissions have no assignment for this role.");

    private IActionResult ConcurrentChange() =>
        Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "The role's permission assignments changed concurrently.");
}