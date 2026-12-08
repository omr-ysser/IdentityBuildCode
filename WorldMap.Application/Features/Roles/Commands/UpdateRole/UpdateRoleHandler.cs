using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Features.Roles.Commands.CreateRole;

namespace WorldMap.Application.Features.Roles.Commands.UpdateRole;

public enum UpdateRoleStatus
{
    Updated,
    Forbidden,
    NotFound,
    NameAlreadyExists
}

public sealed class UpdateRoleHandler(IAppDbContext db)
{
    public async Task<UpdateRoleStatus> HandleAsync(
        Guid actorAccountId,
        UpdateRoleCommand command,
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
            return UpdateRoleStatus.Forbidden;

        var roleToUpdate = await db.Roles
            .AsTracking()
            .SingleOrDefaultAsync(
                role => role.Id == command.RoleId,
                cancellationToken);

        if (roleToUpdate is null)
            return UpdateRoleStatus.NotFound;

        if (roleToUpdate.Name == command.Name)
            return UpdateRoleStatus.Updated;

        var normalizedName = command.Name.ToUpperInvariant();

        if (await NameExistsAsync(command.RoleId, normalizedName, cancellationToken))
            return UpdateRoleStatus.NameAlreadyExists;

        roleToUpdate.Name = command.Name;
        roleToUpdate.NormalizedName = normalizedName;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            if (await NameExistsAsync(command.RoleId, normalizedName, cancellationToken))
                return UpdateRoleStatus.NameAlreadyExists;

            throw;
        }

        return UpdateRoleStatus.Updated;
    }

    private Task<bool> NameExistsAsync(
        Guid roleId,
        string normalizedName,
        CancellationToken cancellationToken)
    {
        return db.Roles
            .IgnoreQueryFilters()
            .AnyAsync(
                role => role.Id != roleId
                    && role.NormalizedName == normalizedName,
                cancellationToken);
    }
}