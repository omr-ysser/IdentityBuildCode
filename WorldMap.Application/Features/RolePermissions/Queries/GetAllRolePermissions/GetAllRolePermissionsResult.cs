namespace WorldMap.Application.Features.RolePermissions.Queries.GetAllRolePermissions;

public enum GetAllRolePermissionsStatus
{
    Success,
    Forbidden
}

public sealed record GetAllRolePermissionsResult(
    GetAllRolePermissionsStatus Status,
    GetAllRolePermissionsResponse? Response = null);