namespace WorldMap.Application.Features.AccountRoles.Commands.ReplaceAccountRoles;

public sealed record ReplaceAccountRolesRequest(
    IReadOnlyList<AccountRoleReplacement?>? Replacements);