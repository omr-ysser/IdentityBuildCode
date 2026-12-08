namespace WorldMap.Application.Features.AccountRoles.Queries.GetAccountRoles;

public enum GetAccountRolesStatus
{
    Success,
    Forbidden,
    AccountNotFound
}

public sealed record GetAccountRolesResult(
    GetAccountRolesStatus Status,
    GetAccountRolesResponse? Response = null);