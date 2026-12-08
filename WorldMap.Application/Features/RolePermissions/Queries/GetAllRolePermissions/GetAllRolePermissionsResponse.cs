using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetAllRolePermissions;

public sealed record RolePermissionsListPermissionResponse(
    Guid PermissionId,
    string Key,
    string Name);

public sealed record RolePermissionsListItemResponse(
    Guid RoleId,
    string Key,
    string Name,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<RolePermissionsListPermissionResponse> Permissions);

public sealed record GetAllRolePermissionsResponse(
    int Page,
    int PageSize,
    int TotalCount,
    IReadOnlyList<RolePermissionsListItemResponse> Roles);