using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Features.Roles.Commands.CreateRole;

namespace WorldMap.Application.Features.Permissions.Commands.Restore;

public sealed class RestorePermissionHandler(IAppDbContext db)
{
    public async Task<RestorePermissionResponse> HandleAsync(
        Guid actorAccountId,
        RestorePermissionCommand command,
        CancellationToken cancellationToken)
    {
        var isSuperAdmin = await (
            from account in db.Accounts
            join accountRole in db.AccountRoles
                on account.Id equals accountRole.AccountId
            join role in db.Roles
                on accountRole.RoleId equals role.Id
            where account.Id == actorAccountId
                && account.Enabled
                && role.Key == CreateRoleHandler.SuperAdminRoleKey
            select account.Id)
            .AnyAsync(cancellationToken);

        if (!isSuperAdmin)
            return new(RestorePermissionStatus.Forbidden);

        var permission = await db.Permissions
            .AsTracking()
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(
                candidate => candidate.Id == command.PermissionId,
                cancellationToken);

        if (permission is null)
            return new(RestorePermissionStatus.NotFound);

        if (permission.DeletedAtUtc is null)
            return new(RestorePermissionStatus.AlreadyActive);

        permission.DeletedAtUtc = null;

        await db.SaveChangesAsync(cancellationToken);

        return new(RestorePermissionStatus.Restored);
    }
}