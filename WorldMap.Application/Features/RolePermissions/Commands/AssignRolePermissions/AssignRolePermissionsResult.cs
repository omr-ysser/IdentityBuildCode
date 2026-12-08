namespace WorldMap.Application.Features.RolePermissions.Commands.AssignRolePermissions;

public enum AssignRolePermissionsResult
{
    Success,
    Forbidden,
    RoleNotFound,
    PermissionsNotFound,
    RoleAlreadyHasPermissions,
    ConcurrentChange
}