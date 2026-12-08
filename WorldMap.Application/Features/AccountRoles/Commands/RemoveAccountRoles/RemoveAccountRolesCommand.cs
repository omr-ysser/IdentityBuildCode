namespace WorldMap.Application.Features.AccountRoles.Commands.RemoveAccountRoles;

public sealed record RemoveAccountRolesCommand(
    Guid AccountId,
    IReadOnlyList<Guid> RoleIds);