namespace WorldMap.Application.Features.AccountRoles.Commands.RestoreAccountRoles;

public sealed record RestoreAccountRolesRequest(
    IReadOnlyList<Guid>? RoleIds);