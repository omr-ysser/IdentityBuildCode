namespace WorldMap.Application.Features.AccountRoles.Commands.RestoreAccountRoles;

public enum RestoreAccountRolesResult
{
    Success,
    Forbidden,
    AccountNotFound,
    MembershipNotFound,
    RoleUnavailable,
    ConcurrentChange
}