namespace WorldMap.Application.Features.RolePermissions.Commands.UpdateRolePermissions;

public enum UpdateRolePermissionsResult
{
    Success,
    Forbidden,
    RoleNotFound,
    PermissionsNotFound,
    ConcurrentChange
}