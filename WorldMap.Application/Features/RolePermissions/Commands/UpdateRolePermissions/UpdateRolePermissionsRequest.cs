using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Commands.UpdateRolePermissions;

public sealed record UpdateRolePermissionsRequest(
    IReadOnlyList<Guid>? PermissionIds);