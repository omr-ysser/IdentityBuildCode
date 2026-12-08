using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Commands.AssignRolePermissions;

public sealed record AssignRolePermissionsCommand(
    Guid RoleId,
    IReadOnlyList<Guid> PermissionIds);