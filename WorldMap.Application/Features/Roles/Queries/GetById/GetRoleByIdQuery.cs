namespace WorldMap.Application.Features.Roles.Queries.GetById;

public sealed record GetRoleByIdQuery(Guid RoleId);

public sealed record RolePermissionResponse(
    Guid Id,
    string Key,
    string Name);

public sealed record GetRoleByIdResponse(
    Guid Id,
    string Key,
    string Name,
    DateTimeOffset CreatedAtUtc,
    Guid? CreatedByAccountId,
    DateTimeOffset? UpdatedAtUtc,
    Guid? UpdatedByAccountId,
    IReadOnlyList<RolePermissionResponse> Permissions);