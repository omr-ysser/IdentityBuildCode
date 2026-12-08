namespace WorldMap.Application.Features.RolePermissions.Queries.GetDeletedRolePermissions;

public enum GetDeletedRolePermissionsStatus
{
    Success,
    Forbidden,
    RoleNotFound
}

public sealed record GetDeletedRolePermissionsResult(
    GetDeletedRolePermissionsStatus Status,
    GetDeletedRolePermissionsResponse? Response = null);