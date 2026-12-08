namespace WorldMap.Application.Features.AccountRoles.Queries.GetAccountsByRole;

public enum GetAccountsByRoleStatus
{
    Success,
    Forbidden,
    RoleNotFound
}

public sealed record GetAccountsByRoleResult(
    GetAccountsByRoleStatus Status,
    GetAccountsByRoleResponse? Response = null);