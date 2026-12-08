namespace WorldMap.Application.Features.AccountRoles.Commands.AssignAccountRole;

public sealed record AssignAccountRoleCommand(Guid AccountId, Guid RoleId);