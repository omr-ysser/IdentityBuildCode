namespace WorldMap.Application.Features.AccountRoles.Queries.GetAccountsByRole;

public sealed record RoleAccountResponse(
    Guid Id,
    string? FullName,
    string Email,
    bool Enabled,
    bool Verified);

public sealed record GetAccountsByRoleResponse(
    Guid RoleId,
    string RoleKey,
    string RoleName,
    int Page,
    int PageSize,
    int TotalCount,
    IReadOnlyList<RoleAccountResponse> Accounts);