using System;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetAllRolePermissions;

public sealed record GetAllRolePermissionsQuery(
    string? Search,
    string? RoleSearch,
    string? PermissionSearch,
    Guid? PermissionId,
    DateTimeOffset? CreatedFromUtc,
    DateTimeOffset? CreatedToUtc,
    int Page,
    int PageSize,
    string SortBy,
    string SortDirection);