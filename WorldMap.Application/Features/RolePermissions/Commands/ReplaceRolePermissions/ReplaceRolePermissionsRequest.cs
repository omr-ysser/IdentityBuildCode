using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Commands.ReplaceRolePermissions;

public sealed record ReplaceRolePermissionsRequest(
    IReadOnlyList<RolePermissionReplacementRequest?>? Replacements);

public sealed record RolePermissionReplacementRequest(
    Guid OldPermissionId,
    Guid NewPermissionId);