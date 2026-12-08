using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Commands.AssignRolePermissions;

public sealed record AssignRolePermissionsRequest(
    IReadOnlyList<Guid>? PermissionIds);