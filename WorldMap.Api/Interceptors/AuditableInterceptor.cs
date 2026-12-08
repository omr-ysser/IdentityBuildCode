using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using WorldMap.Domain.Entities;
using WorldMap.Domain.Entities.Common;

namespace WorldMap.Api.Interceptors;

public sealed class AuditableInterceptor(
    IHttpContextAccessor httpContextAccessor,
    TimeProvider timeProvider) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyChanges(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyChanges(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void ApplyChanges(DbContext? context)
    {
        if (context is null)
            return;

        var utcNow = timeProvider.GetUtcNow();
        var user = httpContextAccessor.HttpContext?.User;
        Guid? actorId = null;

        if (user?.Identity?.IsAuthenticated == true)
        {
            var subject = user.FindFirstValue("sub")
                ?? user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (Guid.TryParse(subject, out var accountId))
                actorId = accountId;
        }

        foreach (var entry in context.ChangeTracker.Entries<Account>())
        {
            if (entry.State != EntityState.Deleted)
                continue;

            entry.State = EntityState.Unchanged;
            entry.Property(account => account.DeletedAtUtc).CurrentValue = utcNow;
            entry.Property(account => account.DeletedByAccountId).CurrentValue = actorId;
            entry.Property(account => account.Enabled).CurrentValue = false;
            entry.Property(account => account.SecurityVersion).CurrentValue = Guid.NewGuid();
        }

        foreach (var entry in context.ChangeTracker.Entries<Role>())
        {
            if (entry.State != EntityState.Deleted)
                continue;

            entry.State = EntityState.Unchanged;

            var deletedAt = entry.Property(role => role.DeletedAtUtc);
            deletedAt.CurrentValue = utcNow;
            deletedAt.IsModified = true;

            var deletedBy = entry.Property(role => role.DeletedByAccountId);
            deletedBy.CurrentValue = actorId;
            deletedBy.IsModified = true;
        }

        var deletedAccountRoles = context.ChangeTracker.Entries<AccountRole>()
            .Where(entry => entry.State == EntityState.Deleted)
            .ToList();

        foreach (var entry in deletedAccountRoles)
        {
            entry.State = EntityState.Unchanged;

            var deletedAt = entry.Property(membership => membership.DeletedAtUtc);
            deletedAt.CurrentValue = utcNow;
            deletedAt.IsModified = true;

            var deletedBy = entry.Property(
                membership => membership.DeletedByAccountId);
            deletedBy.CurrentValue = actorId;
            deletedBy.IsModified = true;
        }

        var deletedRolePermissions = context.ChangeTracker.Entries<RolePermission>()
            .Where(entry => entry.State == EntityState.Deleted)
            .ToList();

        foreach (var entry in deletedRolePermissions)
        {
            entry.State = EntityState.Unchanged;

            var deletedAt = entry.Property(link => link.DeletedAtUtc);
            deletedAt.CurrentValue = utcNow;
            deletedAt.IsModified = true;

            var deletedBy = entry.Property(link => link.DeletedByAccountId);
            deletedBy.CurrentValue = actorId;
            deletedBy.IsModified = true;
        }

        foreach (var entry in context.ChangeTracker.Entries<Permission>())
        {
            var deletedAt = entry.Property(permission => permission.DeletedAtUtc);
            var deletedBy = entry.Property(permission => permission.DeletedByAccountId);

            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Unchanged;

                deletedAt.CurrentValue = utcNow;
                deletedAt.IsModified = true;

                deletedBy.CurrentValue = actorId;
                deletedBy.IsModified = true;

                continue;
            }

            if (entry.State == EntityState.Modified &&
                deletedAt.IsModified &&
                deletedAt.OriginalValue is not null &&
                deletedAt.CurrentValue is null)
            {
                deletedBy.CurrentValue = null;
            }

            var name = entry.Property(permission => permission.Name);

            if (entry.State == EntityState.Added ||
                (entry.State == EntityState.Modified && name.IsModified))
            {
                entry.Property(permission => permission.NormalizedName)
                    .CurrentValue = name.CurrentValue.ToUpperInvariant();
            }
        }

        foreach (var entry in context.ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAtUtc = utcNow;
                entry.Entity.CreatedByAccountId = actorId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(entity => entity.CreatedAtUtc).IsModified = false;
                entry.Property(entity => entity.CreatedByAccountId).IsModified = false;

                var updatedAt = entry.Property(entity => entity.UpdatedAtUtc);
                updatedAt.CurrentValue = utcNow;
                updatedAt.IsModified = true;

                var updatedBy = entry.Property(entity => entity.UpdatedByAccountId);
                updatedBy.CurrentValue = actorId;
                updatedBy.IsModified = true;
            }
        }
    }
}