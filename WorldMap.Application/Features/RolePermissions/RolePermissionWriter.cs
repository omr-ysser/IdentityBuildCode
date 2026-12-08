using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.RolePermissions;

internal enum RolePermissionWriteResult
{
    Success,
    Forbidden,
    RoleNotFound,
    PermissionsNotFound,
    RoleAlreadyHasPermissions,
    SourceAssignmentNotFound,
    TargetAlreadyAssigned,
    ConcurrentChange
}

public sealed class RolePermissionWriter(IAppDbContext db)
{
    private const string SuperAdminRoleKey = "SuperAdmin";

    private enum WriteOperation
    {
        Assign,
        Add,
        ReplaceSelection,
        ReplaceSelected,
        Remove,
        Restore
    }

    internal Task<RolePermissionWriteResult> WriteAsync(
        Guid actorAccountId,
        Guid roleId,
        IReadOnlyList<Guid> permissionIds,
        bool requireNoActivePermissions,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            actorAccountId,
            roleId,
            permissionIds,
            Array.Empty<Guid>(),
            requireNoActivePermissions ? WriteOperation.Assign : WriteOperation.Add,
            cancellationToken);

    internal Task<RolePermissionWriteResult> ReplaceSelectionAsync(
        Guid actorAccountId,
        Guid roleId,
        IReadOnlyList<Guid> permissionIds,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            actorAccountId,
            roleId,
            permissionIds,
            Array.Empty<Guid>(),
            WriteOperation.ReplaceSelection,
            cancellationToken);

    internal Task<RolePermissionWriteResult> ReplaceSelectedAsync(
        Guid actorAccountId,
        Guid roleId,
        IReadOnlyList<Guid> oldPermissionIds,
        IReadOnlyList<Guid> newPermissionIds,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            actorAccountId,
            roleId,
            newPermissionIds,
            oldPermissionIds,
            WriteOperation.ReplaceSelected,
            cancellationToken);

    internal Task<RolePermissionWriteResult> RemoveAsync(
        Guid actorAccountId,
        Guid roleId,
        IReadOnlyList<Guid> permissionIds,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            actorAccountId,
            roleId,
            Array.Empty<Guid>(),
            permissionIds,
            WriteOperation.Remove,
            cancellationToken);

    internal Task<RolePermissionWriteResult> RestoreAsync(
        Guid actorAccountId,
        Guid roleId,
        IReadOnlyList<Guid> permissionIds,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            actorAccountId,
            roleId,
            permissionIds,
            Array.Empty<Guid>(),
            WriteOperation.Restore,
            cancellationToken);

    private Task<RolePermissionWriteResult> ExecuteAsync(
        Guid actorAccountId,
        Guid roleId,
        IReadOnlyList<Guid> permissionIds,
        IReadOnlyList<Guid> oldPermissionIds,
        WriteOperation operation,
        CancellationToken cancellationToken)
    {
        var requestedIds = permissionIds.ToArray();
        var sourceIds = oldPermissionIds.ToArray();
        var strategy = db.Database.CreateExecutionStrategy();

        return strategy.ExecuteAsync(
            token => WriteInTransactionAsync(
                actorAccountId,
                roleId,
                requestedIds,
                sourceIds,
                operation,
                token),
            cancellationToken);
    }

    private async Task<RolePermissionWriteResult> WriteInTransactionAsync(
        Guid actorAccountId,
        Guid roleId,
        Guid[] permissionIds,
        Guid[] oldPermissionIds,
        WriteOperation operation,
        CancellationToken cancellationToken)
    {
        var changedLinks = new List<RolePermission>();

        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            var actorIsSuperAdmin = await (
                from account in db.Accounts
                join membership in db.AccountRoles
                    on account.Id equals membership.AccountId
                join role in db.Roles on membership.RoleId equals role.Id
                where account.Id == actorAccountId
                    && account.Enabled
                    && account.DeletedAtUtc == null
                    && membership.DeletedAtUtc == null
                    && role.DeletedAtUtc == null
                    && role.Key == SuperAdminRoleKey
                select account.Id
            ).AnyAsync(cancellationToken);

            if (!actorIsSuperAdmin)
                return RolePermissionWriteResult.Forbidden;

            var roleExists = await db.Roles.AnyAsync(
                role => role.Id == roleId && role.DeletedAtUtc == null,
                cancellationToken);

            if (!roleExists)
                return RolePermissionWriteResult.RoleNotFound;

            var activePermissions = db.Permissions
                .Where(permission => permission.DeletedAtUtc == null);

            var affectedIds = permissionIds.Union(oldPermissionIds).ToArray();

            if (affectedIds.Length > 0)
            {
                var matchingPermissionCount = await activePermissions.CountAsync(
                    permission => affectedIds.Contains(permission.Id),
                    cancellationToken);

                if (matchingPermissionCount != affectedIds.Length)
                    return RolePermissionWriteResult.PermissionsNotFound;
            }

            if (operation == WriteOperation.Assign)
            {
                var hasActivePermissions = await (
                    from link in db.RolePermissions
                    join permission in activePermissions
                        on link.PermissionId equals permission.Id
                    where link.RoleId == roleId && link.DeletedAtUtc == null
                    select link.PermissionId
                ).AnyAsync(cancellationToken);

                if (hasActivePermissions)
                    return RolePermissionWriteResult.RoleAlreadyHasPermissions;
            }

            var linksForRole = db.RolePermissions
                .IgnoreQueryFilters()
                .AsTracking()
                .Where(link => link.RoleId == roleId);

            var linksToLoad = operation == WriteOperation.ReplaceSelection
                ? linksForRole
                : linksForRole.Where(link => affectedIds.Contains(link.PermissionId));

            var existingLinks = await linksToLoad.ToDictionaryAsync(
                link => link.PermissionId,
                cancellationToken);

            var desiredIds = permissionIds.ToHashSet();
            var sourceIds = oldPermissionIds.ToHashSet();

            if (operation == WriteOperation.ReplaceSelected)
            {
                var sourceMissing = sourceIds.Any(id =>
                    !existingLinks.TryGetValue(id, out var link)
                    || link.DeletedAtUtc != null);

                if (sourceMissing)
                    return RolePermissionWriteResult.SourceAssignmentNotFound;

                var targetAlreadyAssigned = desiredIds.Any(id =>
                    !sourceIds.Contains(id)
                    && existingLinks.TryGetValue(id, out var link)
                    && link.DeletedAtUtc == null);

                if (targetAlreadyAssigned)
                    return RolePermissionWriteResult.TargetAlreadyAssigned;
            }

            if (operation == WriteOperation.Remove
                && sourceIds.Any(id => !existingLinks.ContainsKey(id)))
            {
                return RolePermissionWriteResult.SourceAssignmentNotFound;
            }

            if (operation == WriteOperation.Restore
                && desiredIds.Any(id => !existingLinks.ContainsKey(id)))
            {
                return RolePermissionWriteResult.SourceAssignmentNotFound;
            }

            if (operation is WriteOperation.ReplaceSelection
                or WriteOperation.ReplaceSelected
                or WriteOperation.Remove)
            {
                foreach (var link in existingLinks.Values)
                {
                    var isRemovalCandidate =
                        operation == WriteOperation.ReplaceSelection
                        || sourceIds.Contains(link.PermissionId);

                    if (isRemovalCandidate
                        && link.DeletedAtUtc == null
                        && !desiredIds.Contains(link.PermissionId))
                    {
                        changedLinks.Add(link);
                        db.RolePermissions.Remove(link);
                    }
                }
            }

            foreach (var permissionId in permissionIds)
            {
                if (existingLinks.TryGetValue(permissionId, out var link))
                {
                    if (link.DeletedAtUtc != null)
                    {
                        changedLinks.Add(link);
                        link.DeletedAtUtc = null;
                        link.DeletedByAccountId = null;
                    }

                    continue;
                }

                var newLink = new RolePermission
                {
                    RoleId = roleId,
                    PermissionId = permissionId
                };

                changedLinks.Add(newLink);
                db.RolePermissions.Add(newLink);
            }

            if (changedLinks.Count > 0)
                await db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return RolePermissionWriteResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            DetachLinks(changedLinks);
            return RolePermissionWriteResult.ConcurrentChange;
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException
            {
                Number: 1205 or 2601 or 2627
            })
        {
            DetachLinks(changedLinks);
            return RolePermissionWriteResult.ConcurrentChange;
        }
        catch (SqlException exception) when (exception.Number == 1205)
        {
            DetachLinks(changedLinks);
            return RolePermissionWriteResult.ConcurrentChange;
        }
        catch
        {
            DetachLinks(changedLinks);
            throw;
        }
    }

    private void DetachLinks(List<RolePermission> links)
    {
        if (links.Count == 0)
            return;

        var context = db.Database.GetService<ICurrentDbContext>().Context;

        foreach (var link in links)
        {
            context.Entry(link).State = EntityState.Detached;
        }
    }
}