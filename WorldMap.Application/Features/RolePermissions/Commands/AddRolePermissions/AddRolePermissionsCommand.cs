using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Commands.AddRolePermissions;

public sealed record AddRolePermissionsCommand(
    Guid RoleId,
    IReadOnlyList<Guid> PermissionIds);