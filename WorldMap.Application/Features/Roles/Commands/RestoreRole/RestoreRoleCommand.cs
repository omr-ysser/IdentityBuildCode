using System;
using System.Collections.Generic;
using System.Text;


namespace WorldMap.Application.Features.Roles.Commands.RestoreRole;

public sealed record RestoreRoleCommand(Guid RoleId);
