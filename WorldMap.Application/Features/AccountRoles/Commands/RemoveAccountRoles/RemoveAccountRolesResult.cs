namespace WorldMap.Application.Features.AccountRoles.Commands.RemoveAccountRoles;

public enum RemoveAccountRolesResult
{
    Success,
    Forbidden,
    AccountNotFound,
    LastActiveRole,
    ConcurrentChange
}