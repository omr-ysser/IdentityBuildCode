using System;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetRolesByPermission;

public sealed record GetRolesByPermissionQuery(
    Guid PermissionId,
    int Page,
    int PageSize);