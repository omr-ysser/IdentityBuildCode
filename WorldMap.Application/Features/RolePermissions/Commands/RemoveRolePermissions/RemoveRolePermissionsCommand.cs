using System;
using System.Collections.Generic;

namespace WorldMap.Application.Features.RolePermissions.Commands.RemoveRolePermissions;

public sealed record RemoveRolePermissionsCommand(
    Guid RoleId,
    IReadOnlyList<Guid> PermissionIds);