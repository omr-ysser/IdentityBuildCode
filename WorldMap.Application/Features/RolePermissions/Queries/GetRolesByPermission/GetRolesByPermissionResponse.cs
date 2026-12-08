using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetRolesByPermission;

public sealed record RoleByPermissionItemResponse(
    Guid RoleId,
    string Key,
    string Name);

public sealed record GetRolesByPermissionResponse(
    Guid PermissionId,
    int Page,
    int PageSize,
    int TotalCount,
    IReadOnlyList<RoleByPermissionItemResponse> Roles);