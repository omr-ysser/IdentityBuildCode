using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Abstractions.Security;
using WorldMap.Application.Authorization;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.Auth.Register.Managed;

public enum CreateManagedAccountStatus
{
    Created,
    Forbidden,
    RoleUnavailable,
    EmailAlreadyExists
}

public sealed record CreateManagedAccountResult(
    CreateManagedAccountStatus Status,
    Guid? AccountId = null,
    string? RoleKey = null);

public sealed class CreateManagedAccountHandler(
    IAppDbContext db,
    IPasswordHasher passwordHasher)
{
    public async Task<CreateManagedAccountResult> HandleAsync(
        Guid actorAccountId,
        CreateManagedAccountCommand command,
        CancellationToken cancellationToken)
    {
        var permissions = await (
            from actor in db.Accounts
            join accountRole in db.AccountRoles
                on actor.Id equals accountRole.AccountId
            join rolePermission in db.RolePermissions
                on accountRole.RoleId equals rolePermission.RoleId
            join permission in db.Permissions
                on rolePermission.PermissionId equals permission.Id
            where actor.Id == actorAccountId
                && actor.Enabled
                && actor.Verified
            select permission.Key)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (!permissions.Contains(
                PermissionCatalog.AccountsCreate, StringComparer.Ordinal)
            || !permissions.Contains(
                PermissionCatalog.RolesAssign, StringComparer.Ordinal))
        {
            return new(CreateManagedAccountStatus.Forbidden);
        }

        var roleKey = command.RoleKey.Trim().ToUpperInvariant() switch
        {
            "MEMBER" => "Member",
            "CONTRIBUTOR" => "Contributor",
            "EDITOR" => "Editor",
            "ADMIN" => "Admin",
            "SUPERADMIN" => "SuperAdmin",
            _ => null
        };

        if (roleKey is null)
            return new(CreateManagedAccountStatus.RoleUnavailable);

        if ((roleKey is "Admin" or "SuperAdmin")
            && !permissions.Contains(
                PermissionCatalog.RolesAssignPrivileged, StringComparer.Ordinal))
        {
            return new(CreateManagedAccountStatus.Forbidden);
        }

        var roleId = await db.Roles
            .Where(role => role.Key == roleKey)
            .Select(role => (Guid?)role.Id)
            .SingleOrDefaultAsync(cancellationToken);

        if (roleId is not Guid assignedRoleId)
            return new(CreateManagedAccountStatus.RoleUnavailable);

        var email = command.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        if (await EmailExistsAsync(normalizedEmail, cancellationToken))
            return new(CreateManagedAccountStatus.EmailAlreadyExists);

        var account = new Account
        {
            Id = Guid.NewGuid(),
            Email = email,
            NormalizedEmail = normalizedEmail,
            PasswordHash = passwordHasher.Hash(command.Password),
            Enabled = true,
            Verified = false
        };

        db.Accounts.Add(account);

        db.AccountRoles.Add(new AccountRole
        {
            AccountId = account.Id,
            RoleId = assignedRoleId
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            if (await EmailExistsAsync(normalizedEmail, cancellationToken))
                return new(CreateManagedAccountStatus.EmailAlreadyExists);

            throw;
        }

        return new(CreateManagedAccountStatus.Created, account.Id, roleKey);
    }

    private Task<bool> EmailExistsAsync(
        string normalizedEmail,
        CancellationToken cancellationToken) =>
        db.Accounts.AnyAsync(
            account => account.NormalizedEmail == normalizedEmail,
            cancellationToken);
}