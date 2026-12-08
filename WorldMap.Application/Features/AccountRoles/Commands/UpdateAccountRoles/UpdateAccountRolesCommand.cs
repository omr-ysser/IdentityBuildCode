namespace WorldMap.Application.Features.AccountRoles.Commands.UpdateAccountRoles;

public sealed record UpdateAccountRolesCommand(
    Guid AccountId,
    IReadOnlyList<Guid> RoleIds);