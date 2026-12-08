namespace WorldMap.Application.Features.AccountRoles.Commands.UpdateAccountRoles;

public sealed record UpdateAccountRolesRequest(IReadOnlyList<Guid>? RoleIds);