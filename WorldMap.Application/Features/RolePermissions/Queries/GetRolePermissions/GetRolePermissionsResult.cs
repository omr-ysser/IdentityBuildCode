namespace WorldMap.Application.Features.RolePermissions.Queries.GetRolePermissions;

public enum GetRolePermissionsStatus
{
    Success,
    Forbidden,
    RoleNotFound
}

public sealed record GetRolePermissionsResult(
    GetRolePermissionsStatus Status,
    GetRolePermissionsResponse? Response = null);