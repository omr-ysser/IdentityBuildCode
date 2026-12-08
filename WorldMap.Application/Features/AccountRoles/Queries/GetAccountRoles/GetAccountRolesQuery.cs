namespace WorldMap.Application.Features.AccountRoles.Queries.GetAccountRoles;

public sealed record GetAccountRolesQuery(
    Guid AccountId,
    bool DeletedOnly = false);