namespace WorldMap.Application.Features.AccountRoles.Queries.GetAllAccountRoles;

public sealed record GetAllAccountRolesQuery(
    string? Search = null,
    string? AccountSearch = null,
    string? RoleSearch = null,
    Guid? RoleId = null,
    bool? Enabled = null,
    bool? Verified = null,
    string SortBy = "email",
    string SortDirection = "asc",
    int Page = 1,
    int PageSize = 20);