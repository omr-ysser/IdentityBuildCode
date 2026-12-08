using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Commands.RestoreRolePermissions;

public sealed record RestoreRolePermissionsCommand(
    Guid RoleId,
    IReadOnlyList<Guid> PermissionIds);