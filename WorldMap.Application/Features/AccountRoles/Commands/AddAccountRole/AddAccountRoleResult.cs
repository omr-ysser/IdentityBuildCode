namespace WorldMap.Application.Features.AccountRoles.Commands.AddAccountRole;

public enum AddAccountRoleResult
{
    Success,
    Forbidden,
    AccountNotFound,
    RoleNotFound,
    AccountHasNoRoles,
    ConcurrentChange
}