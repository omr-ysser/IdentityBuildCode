namespace WorldMap.Application.Features.RolePermissions.Queries.GetRolesByPermission;

public enum GetRolesByPermissionStatus
{
    Success,
    Forbidden,
    PermissionNotFound
}

public sealed record GetRolesByPermissionResult(
    GetRolesByPermissionStatus Status,
    GetRolesByPermissionResponse? Response = null);