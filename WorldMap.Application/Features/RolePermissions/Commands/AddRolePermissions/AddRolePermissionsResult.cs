namespace WorldMap.Application.Features.RolePermissions.Commands.AddRolePermissions;

public enum AddRolePermissionsResult
{
    Success,
    Forbidden,
    RoleNotFound,
    PermissionsNotFound,
    ConcurrentChange
}