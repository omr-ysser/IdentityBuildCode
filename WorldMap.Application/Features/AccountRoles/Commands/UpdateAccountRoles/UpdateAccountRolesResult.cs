namespace WorldMap.Application.Features.AccountRoles.Commands.UpdateAccountRoles;

public enum UpdateAccountRolesResult
{
    Success,
    Forbidden,
    AccountNotFound,
    RoleNotFound,
    ConcurrentChange
}