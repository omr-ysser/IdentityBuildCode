namespace WorldMap.Application.Features.RolePermissions.Commands.ReplaceRolePermissions;

public enum ReplaceRolePermissionsResult
{
    Success,
    Forbidden,
    RoleNotFound,
    PermissionsNotFound,
    SourceAssignmentNotFound,
    TargetAlreadyAssigned,
    ConcurrentChange
}