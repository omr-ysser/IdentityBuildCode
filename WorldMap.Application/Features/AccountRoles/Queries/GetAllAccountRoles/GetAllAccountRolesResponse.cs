namespace WorldMap.Application.Features.AccountRoles.Queries.GetAllAccountRoles;

public sealed record AccountRoleListItem(
    Guid Id,
    string Key,
    string Name);

public sealed record AccountWithRolesListItem(
    Guid Id,
    string? FullName,
    string Email,
    bool Enabled,
    bool Verified,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<AccountRoleListItem> Roles);

public sealed record GetAllAccountRolesResponse(
    int Page,
    int PageSize,
    int TotalCount,
    IReadOnlyList<AccountWithRolesListItem> Accounts);