using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetDeletedRolePermissions;

public sealed record DeletedRolePermissionItemResponse(
    Guid PermissionId,
    string Key,
    string Name,
    DateTimeOffset DeletedAtUtc,
    Guid? DeletedByAccountId);

public sealed record GetDeletedRolePermissionsResponse(
    Guid RoleId,
    IReadOnlyList<DeletedRolePermissionItemResponse> Permissions);