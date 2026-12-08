namespace WorldMap.Application.Features.RolePermissions.Commands.RestoreRolePermissions;

public enum RestoreRolePermissionsResult
{
    Success,
    Forbidden,
    RoleNotFound,
    PermissionsNotFound,
    AssignmentNotFound,
    ConcurrentChange
}