namespace WorldMap.Application.Features.AccountRoles.Commands.AddAccountRole;

public sealed record AddAccountRoleCommand(Guid AccountId, Guid RoleId);