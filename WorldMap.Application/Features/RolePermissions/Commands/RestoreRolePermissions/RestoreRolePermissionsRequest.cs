using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Commands.RestoreRolePermissions;

public sealed record RestoreRolePermissionsRequest(
    IReadOnlyList<Guid>? PermissionIds);