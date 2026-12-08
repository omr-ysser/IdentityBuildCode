namespace WorldMap.Application.Features.AccountRoles.Queries.GetAccountRoles;

public sealed record AssignedAccountRoleResponse(
    Guid Id,
    string Key,
    string Name);

public sealed record GetAccountRolesResponse(
    Guid AccountId,
    IReadOnlyList<AssignedAccountRoleResponse> Roles,
    bool CanAssignPrivilegedRoles);