using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace WorldMap.Application.Features.Roles.Commands.DeleteRole;

public sealed record DeleteRoleCommand(Guid RoleId);