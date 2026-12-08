namespace WorldMap.Application.Features.Permissions.Queries.GetById;

public sealed record GetPermissionByIdQuery(
    Guid PermissionId,
    bool IncludeDeleted = false);