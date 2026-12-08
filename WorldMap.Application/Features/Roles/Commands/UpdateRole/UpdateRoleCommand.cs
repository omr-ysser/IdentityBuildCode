using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace WorldMap.Application.Features.Roles.Commands.UpdateRole;

public sealed record UpdateRoleCommand(Guid RoleId, string Name);
