namespace WorldMap.Application.Features.AccountRoles.Commands.ReplaceAccountRoles;

public sealed record AccountRoleReplacement(
    Guid OldRoleId,
    Guid NewRoleId);

public sealed record ReplaceAccountRolesCommand(
    Guid AccountId,
    IReadOnlyList<AccountRoleReplacement?> Replacements);