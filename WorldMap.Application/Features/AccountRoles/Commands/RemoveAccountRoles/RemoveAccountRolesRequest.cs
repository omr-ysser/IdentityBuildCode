namespace WorldMap.Application.Features.AccountRoles.Commands.RemoveAccountRoles;

public sealed record RemoveAccountRolesRequest(IReadOnlyList<Guid>? RoleIds);