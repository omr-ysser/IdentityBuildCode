namespace WorldMap.Application.Features.AccountRoles.Queries.GetAccountsByRole;

public sealed record GetAccountsByRoleQuery(
    Guid RoleId,
    int Page = 1,
    int PageSize = 20);