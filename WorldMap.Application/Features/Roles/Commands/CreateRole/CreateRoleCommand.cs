using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Roles.Commands.CreateRole;

public sealed record CreateRoleCommand(string Key, string Name);

public sealed record CreateRoleResponse(Guid Id, string Key, string Name);