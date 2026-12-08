using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Abstractions.Security;
using WorldMap.Application.Authorization;
using WorldMap.Domain.Entities;

namespace WorldMap.Infrastructure.Persistence.Seeding;

public sealed record DevelopmentAccountSeed(
    string RoleKey,
    string? Email,
    string? Password);

public sealed class AuthDataSeeder(
    IAppDbContext db,
    IPasswordHasher passwords)
{
    private static readonly (string Key, string Name)[] RequiredRoles =
    [
        ("Member", "Member"),
        ("Contributor", "Contributor"),
        ("Editor", "Editor"),
        ("Admin", "Administrator"),
        ("SuperAdmin", "Super Administrator")
    ];

    public async Task<int> SeedAsync(
        IReadOnlyCollection<DevelopmentAccountSeed>? developmentAccounts,
        CancellationToken cancellationToken = default)
    {
        var roles = await db.Roles.ToDictionaryAsync(
            role => role.Key,
            StringComparer.OrdinalIgnoreCase,
            cancellationToken);

        foreach (var (key, name) in RequiredRoles)
        {
            if (roles.ContainsKey(key))
                continue;

            var role = new Role
            {
                Id = Guid.NewGuid(),
                Key = key,
                Name = name,
                NormalizedName = name.ToUpperInvariant()
            };

            db.Roles.Add(role);
            roles.Add(key, role);
        }

        foreach (var definition in PermissionCatalog.All)
        {
            var permission = await db.Permissions.SingleOrDefaultAsync(
                item => item.Key == definition.Key,
                cancellationToken);

            if (permission is null)
            {
                permission = new Permission
                {
                    Id = Guid.NewGuid(),
                    Key = definition.Key,
                    Name = definition.Name,
                    NormalizedName = definition.Name.ToUpperInvariant()
                };

                db.Permissions.Add(permission);
            }

            foreach (var roleKey in definition.RoleKeys)
            {
                await AddRolePermissionIfMissingAsync(
                    roles[roleKey].Id,
                    permission.Id,
                    cancellationToken);
            }
        }

        if (developmentAccounts is not null)
        {
            var accountsByRole = developmentAccounts.ToDictionary(
                account => account.RoleKey,
                StringComparer.OrdinalIgnoreCase);

            var usedEmails = new HashSet<string>(StringComparer.Ordinal);

            foreach (var (roleKey, _) in RequiredRoles)
            {
                if (!accountsByRole.TryGetValue(roleKey, out var settings))
                {
                    throw new InvalidOperationException(
                        $"Configure a development seed account for role '{roleKey}'.");
                }

                await AddDevelopmentAccountIfMissingAsync(
                    roles[roleKey],
                    settings,
                    usedEmails,
                    cancellationToken);
            }
        }

        return await db.SaveChangesAsync(cancellationToken);
    }

    private async Task AddRolePermissionIfMissingAsync(
        Guid roleId,
        Guid permissionId,
        CancellationToken cancellationToken)
    {
        var exists = await db.RolePermissions.AnyAsync(
            link => link.RoleId == roleId
                && link.PermissionId == permissionId,
            cancellationToken);

        if (exists)
            return;

        db.RolePermissions.Add(new RolePermission
        {
            RoleId = roleId,
            PermissionId = permissionId
        });
    }

    private async Task AddDevelopmentAccountIfMissingAsync(
        Role role,
        DevelopmentAccountSeed settings,
        HashSet<string> usedEmails,
        CancellationToken cancellationToken)
    {
        var email = settings.Email?.Trim();

        if (string.IsNullOrWhiteSpace(email)
            || email.Length > 254
            || !MailAddress.TryCreate(email, out var address)
            || address.Address != email)
        {
            throw new InvalidOperationException(
                $"Configure a valid development email for role '{role.Key}'.");
        }

        var normalizedEmail = email.ToUpperInvariant();

        if (!usedEmails.Add(normalizedEmail))
        {
            throw new InvalidOperationException(
                "Each development role must have a distinct email.");
        }

        var existingAccountId = await db.Accounts
            .Where(account => account.NormalizedEmail == normalizedEmail)
            .Select(account => (Guid?)account.Id)
            .SingleOrDefaultAsync(cancellationToken);

        if (existingAccountId is Guid accountId)
        {
            var assignedRoleIds = await db.AccountRoles
                .Where(link => link.AccountId == accountId)
                .Select(link => link.RoleId)
                .ToListAsync(cancellationToken);

            if (assignedRoleIds.Count != 1 || assignedRoleIds[0] != role.Id)
            {
                throw new InvalidOperationException(
                    $"The configured account for role '{role.Key}' already exists " +
                    "with different role assignments. Configure a distinct test email.");
            }

            return;
        }

        var password = settings.Password;

        if (string.IsNullOrWhiteSpace(password)
            || password.Length is < 15 or > 128)
        {
            throw new InvalidOperationException(
                $"Configure a development password of 15–128 characters " +
                $"for role '{role.Key}'.");
        }

        var account = new Account
        {
            Id = Guid.NewGuid(),
            Email = email,
            NormalizedEmail = normalizedEmail,
            PasswordHash = passwords.Hash(password),
            Enabled = true,
            Verified = true
        };

        db.Accounts.Add(account);

        db.AccountRoles.Add(new AccountRole
        {
            AccountId = account.Id,
            RoleId = role.Id
        });
    }
}