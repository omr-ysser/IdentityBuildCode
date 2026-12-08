using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Commands.ReplaceRolePermissions;

public sealed record ReplaceRolePermissionsCommand(
    Guid RoleId,
    IReadOnlyList<RolePermissionReplacement> Replacements);

public sealed record RolePermissionReplacement(
    Guid OldPermissionId,
    Guid NewPermissionId);