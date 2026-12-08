namespace WorldMap.Application.Features.AccountRoles.Commands.RestoreAccountRoles;

public sealed record RestoreAccountRolesCommand(
    Guid AccountId,
    IReadOnlyList<Guid> RoleIds);