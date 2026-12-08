using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetRolePermissions;

public sealed record RolePermissionItemResponse(
    Guid PermissionId,
    string Key,
    string Name);

public sealed record GetRolePermissionsResponse(
    Guid RoleId,
    IReadOnlyList<RolePermissionItemResponse> Permissions);