using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.Roles.Queries.GetAll;

public enum RoleListStatus
{
    Active,
    Deleted,
    All
}

public enum RoleSortBy
{
    Name,
    Key,
    CreatedAtUtc,
    UpdatedAtUtc
}

public enum RoleSortDirection
{
    Asc,
    Desc
}

public sealed record GetAllRolesQuery(
    string? Search = null,
    RoleListStatus Status = RoleListStatus.Active,
    DateTimeOffset? CreatedFromUtc = null,
    DateTimeOffset? CreatedBeforeUtc = null,
    RoleSortBy SortBy = RoleSortBy.Name,
    RoleSortDirection SortDirection = RoleSortDirection.Asc,
    int Page = 1,
    int PageSize = 20);

public sealed record RoleListItemResponse(
    Guid Id,
    string Key,
    string Name,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    DateTimeOffset? DeletedAtUtc);

public sealed record GetAllRolesResponse(
    IReadOnlyList<RoleListItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);