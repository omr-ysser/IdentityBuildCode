namespace WorldMap.Application.Features.RolePermissions.Commands.RemoveRolePermissions;

public enum RemoveRolePermissionsResult
{
    Success,
    Forbidden,
    RoleNotFound,
    PermissionsNotFound,
    AssignmentNotFound,
    ConcurrentChange
}