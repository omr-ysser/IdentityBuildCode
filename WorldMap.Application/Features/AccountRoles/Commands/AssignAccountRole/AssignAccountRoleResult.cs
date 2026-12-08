namespace WorldMap.Application.Features.AccountRoles.Commands.AssignAccountRole;

public enum AssignAccountRoleResult
{
    Success,
    Forbidden,
    AccountNotFound,
    RoleNotFound,
    AccountAlreadyHasRoles,
    ConcurrentChange
}