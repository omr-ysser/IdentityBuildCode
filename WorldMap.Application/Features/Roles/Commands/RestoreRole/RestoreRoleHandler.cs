using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Features.Roles.Commands.CreateRole;

namespace WorldMap.Application.Features.Roles.Commands.RestoreRole;

public enum RestoreRoleStatus
{
    Restored,
    Forbidden,
    NotFound
}

public sealed class RestoreRoleHandler(IAppDbContext db)
{
    public async Task<RestoreRoleStatus> HandleAsync(
        Guid actorAccountId,
        RestoreRoleCommand command,
        CancellationToken cancellationToken)
    {
        var isSuperAdmin = await (
            from account in db.Accounts
            join membership in db.AccountRoles
                on account.Id equals membership.AccountId
            join role in db.Roles
                on membership.RoleId equals role.Id
            where account.Id == actorAccountId
                && account.Enabled
                && role.Key == CreateRoleHandler.SuperAdminRoleKey
            select account.Id)
            .AnyAsync(cancellationToken);

        if (!isSuperAdmin)
            return RestoreRoleStatus.Forbidden;

        var targetRole = await db.Roles
            .IgnoreQueryFilters()
            .AsTracking()
            .SingleOrDefaultAsync(
                role => role.Id == command.RoleId,
                cancellationToken);

        if (targetRole is null)
            return RestoreRoleStatus.NotFound;

        if (targetRole.DeletedAtUtc is null)
            return RestoreRoleStatus.Restored;

        targetRole.DeletedAtUtc = null;
        targetRole.DeletedByAccountId = null;

        await db.SaveChangesAsync(cancellationToken);

        return RestoreRoleStatus.Restored;
    }
}