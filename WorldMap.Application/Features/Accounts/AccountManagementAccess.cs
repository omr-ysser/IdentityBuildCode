using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;

namespace WorldMap.Application.Features.Accounts;

internal static class AccountManagementAccess
{
    public static Task<string[]> GetActorPermissionsAsync(
        IAppDbContext db,
        Guid actorAccountId,
        CancellationToken cancellationToken)
    {
        return (
            from account in db.Accounts
            join accountRole in db.AccountRoles
                on account.Id equals accountRole.AccountId
            join rolePermission in db.RolePermissions
                on accountRole.RoleId equals rolePermission.RoleId
            join permission in db.Permissions
                on rolePermission.PermissionId equals permission.Id
            where account.Id == actorAccountId
                && account.Enabled
                && account.Verified
            select permission.Key)
            .Distinct()
            .ToArrayAsync(cancellationToken);
    }

    public static Task<string[]> GetTargetRolesAsync(
        IAppDbContext db,
        Guid accountId,
        CancellationToken cancellationToken)
    {
        return (
            from accountRole in db.AccountRoles
            join role in db.Roles
                on accountRole.RoleId equals role.Id
            where accountRole.AccountId == accountId
            select role.Key)
            .ToArrayAsync(cancellationToken);
    }
}