namespace WorldMap.Application.Features.AccountRoles.Commands.ReplaceAccountRoles;

public enum ReplaceAccountRolesResult
{
    Success,
    Forbidden,
    AccountNotFound,
    OldRoleNotAssigned,
    NewRoleNotFound,
    NewRoleAlreadyAssigned,
    ConcurrentChange
}