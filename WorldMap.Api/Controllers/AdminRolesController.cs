using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorldMap.Application.Features.Roles.Commands.CreateRole;
using WorldMap.Application.Features.Roles.Commands.DeleteRole;
using WorldMap.Application.Features.Roles.Commands.RestoreRole;
using WorldMap.Application.Features.Roles.Commands.UpdateRole;
using WorldMap.Application.Features.Roles.Queries.GetAll;
using WorldMap.Application.Features.Roles.Queries.GetById;

namespace WorldMap.Api.Controllers;

[ApiController]
[Authorize(Roles = CreateRoleHandler.SuperAdminRoleKey)]
[Tags("Roles")]
[Route("api/admin/roles")]
public sealed class AdminRolesController(
    CreateRoleHandler createRoleHandler,
    IValidator<CreateRoleCommand> createRoleValidator,
    DeleteRoleHandler deleteRoleHandler) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<GetAllRolesResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetAllRolesRequest request,
        [FromServices] GetAllRolesHandler getAllRolesHandler,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var actorAccountId))
            return Unauthorized();

        var query = new GetAllRolesQuery(
            request.Search,
            request.Status,
            request.CreatedFromUtc,
            request.CreatedBeforeUtc,
            request.SortBy,
            request.SortDirection,
            request.Page,
            request.PageSize);

        var result = await getAllRolesHandler.HandleAsync(
            actorAccountId,
            query,
            cancellationToken);

        if (result.IsForbidden)
            return Forbid();

        return Ok(result.Response);
    }

    [HttpGet("{roleId:guid}")]
    [ProducesResponseType<GetRoleByIdResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(
        Guid roleId,
        [FromServices] GetRoleByIdHandler getRoleByIdHandler,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var actorAccountId))
            return Unauthorized();

        var result = await getRoleByIdHandler.HandleAsync(
            actorAccountId,
            new GetRoleByIdQuery(roleId),
            cancellationToken);

        return result.Status switch
        {
            GetRoleByIdStatus.Found => Ok(result.Role),
            GetRoleByIdStatus.Forbidden => Forbid(),
            GetRoleByIdStatus.NotFound => NotFound(),
            _ => throw new InvalidOperationException("Unexpected role lookup result.")
        };
    }

    [HttpPost]
    [ProducesResponseType<CreateRoleResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        CreateRoleCommand request,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var actorAccountId))
            return Unauthorized();

        var command = new CreateRoleCommand(
            request.Key?.Trim() ?? string.Empty,
            request.Name?.Trim() ?? string.Empty);

        var validation = await createRoleValidator.ValidateAsync(
            command,
            cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        var result = await createRoleHandler.HandleAsync(
            actorAccountId,
            command,
            cancellationToken);

        return result.Status switch
        {
            CreateRoleStatus.Created =>
                StatusCode(StatusCodes.Status201Created, result.Role),

            CreateRoleStatus.Forbidden => Forbid(),

            CreateRoleStatus.AlreadyExists => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "A role with this key or name already exists."),

            _ => throw new InvalidOperationException("Unexpected role creation result.")
        };
    }

    [HttpPatch("{roleId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(
        Guid roleId,
        [FromBody] UpdateRoleRequest request,
        [FromServices] UpdateRoleHandler updateRoleHandler,
        [FromServices] IValidator<UpdateRoleCommand> updateRoleValidator,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var actorAccountId))
            return Unauthorized();

        var command = new UpdateRoleCommand(
            roleId,
            request.Name?.Trim() ?? string.Empty);

        var validation = await updateRoleValidator.ValidateAsync(
            command,
            cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        var status = await updateRoleHandler.HandleAsync(
            actorAccountId,
            command,
            cancellationToken);

        return status switch
        {
            UpdateRoleStatus.Updated => NoContent(),
            UpdateRoleStatus.Forbidden => Forbid(),
            UpdateRoleStatus.NotFound => NotFound(),

            UpdateRoleStatus.NameAlreadyExists => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "A role with this name already exists."),

            _ => throw new InvalidOperationException("Unexpected role update result.")
        };
    }

    [HttpDelete("{roleId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(
        Guid roleId,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var actorAccountId))
            return Unauthorized();

        var status = await deleteRoleHandler.HandleAsync(
            actorAccountId,
            new DeleteRoleCommand(roleId),
            cancellationToken);

        return status switch
        {
            DeleteRoleStatus.Deleted => NoContent(),
            DeleteRoleStatus.Forbidden => Forbid(),
            DeleteRoleStatus.NotFound => NotFound(),

            DeleteRoleStatus.ProtectedRole => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "A built-in role cannot be deleted."),

            DeleteRoleStatus.RoleInUse => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Remove the role from its assigned accounts before deleting it."),

            _ => throw new InvalidOperationException("Unexpected role deletion result.")
        };
    }

    [HttpPost("{roleId:guid}/restore")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Restore(
        Guid roleId,
        [FromServices] RestoreRoleHandler restoreRoleHandler,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var actorAccountId))
            return Unauthorized();

        var status = await restoreRoleHandler.HandleAsync(
            actorAccountId,
            new RestoreRoleCommand(roleId),
            cancellationToken);

        return status switch
        {
            RestoreRoleStatus.Restored => NoContent(),
            RestoreRoleStatus.Forbidden => Forbid(),
            RestoreRoleStatus.NotFound => NotFound(),
            _ => throw new InvalidOperationException("Unexpected role restore result.")
        };
    }
}

public sealed record UpdateRoleRequest(string? Name);

public sealed class GetAllRolesRequest : IValidatableObject
{
    [StringLength(100)]
    public string? Search { get; set; }

    [EnumDataType(typeof(RoleListStatus))]
    public RoleListStatus Status { get; set; } = RoleListStatus.Active;

    public DateTimeOffset? CreatedFromUtc { get; set; }
    public DateTimeOffset? CreatedBeforeUtc { get; set; }

    [EnumDataType(typeof(RoleSortBy))]
    public RoleSortBy SortBy { get; set; } = RoleSortBy.Name;

    [EnumDataType(typeof(RoleSortDirection))]
    public RoleSortDirection SortDirection { get; set; } = RoleSortDirection.Asc;

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (CreatedFromUtc is { } fromUtc
            && CreatedBeforeUtc is { } beforeUtc
            && fromUtc >= beforeUtc)
        {
            yield return new ValidationResult(
                "CreatedBeforeUtc must be later than CreatedFromUtc.",
                [nameof(CreatedFromUtc), nameof(CreatedBeforeUtc)]);
        }
    }
}