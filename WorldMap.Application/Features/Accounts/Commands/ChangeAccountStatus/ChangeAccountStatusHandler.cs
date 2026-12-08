using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;

namespace WorldMap.Application.Features.Accounts.Commands.ChangeAccountStatus;

public sealed class ChangeAccountStatusHandler(IAppDbContext db)
{
    public async Task<ChangeAccountStatusResponse> HandleAsync(
        Guid actorAccountId,
        ChangeAccountStatusCommand command,
        CancellationToken cancellationToken)
    {
        if (command.AccountId == Guid.Empty || command.IsActive is not bool isActive)
        {
            return new(ChangeAccountStatusResult.InvalidRequest);
        }

        var permissions = await AccountManagementAccess.GetActorPermissionsAsync(
            db, actorAccountId, cancellationToken);

        if (!permissions.Contains(
                PermissionCatalog.AccountsChangeStatus, StringComparer.Ordinal))
        {
            return new(ChangeAccountStatusResult.Forbidden);
        }

        if (!isActive && actorAccountId == command.AccountId)
        {
            return new(ChangeAccountStatusResult.Forbidden);
        }

        var account = await db.Accounts.SingleOrDefaultAsync(
            candidate => candidate.Id == command.AccountId,
            cancellationToken);

        if (account is null)
        {
            return new(ChangeAccountStatusResult.NotFound);
        }

        var targetRoles = await AccountManagementAccess.GetTargetRolesAsync(
            db, account.Id, cancellationToken);

        if (targetRoles.Contains("SuperAdmin", StringComparer.Ordinal))
        {
            return new(ChangeAccountStatusResult.Forbidden);
        }

        var targetIsAdmin = targetRoles.Contains("Admin", StringComparer.Ordinal);
        var canManageAdmin = permissions.Contains(
            PermissionCatalog.RolesAssignPrivileged,
            StringComparer.Ordinal);

        if (targetIsAdmin && !canManageAdmin)
        {
            return new(ChangeAccountStatusResult.Forbidden);
        }

        if (account.Enabled == isActive)
        {
            return new(ChangeAccountStatusResult.Saved);
        }

        account.Enabled = isActive;
        account.SecurityVersion = Guid.NewGuid();

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new(ChangeAccountStatusResult.Saved);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new(ChangeAccountStatusResult.Conflict);
        }
    }
}
