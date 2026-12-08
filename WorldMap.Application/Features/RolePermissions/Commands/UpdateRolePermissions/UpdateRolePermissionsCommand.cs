using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Commands.UpdateRolePermissions;

public sealed record UpdateRolePermissionsCommand(
    Guid RoleId,
    IReadOnlyList<Guid>? PermissionIds);