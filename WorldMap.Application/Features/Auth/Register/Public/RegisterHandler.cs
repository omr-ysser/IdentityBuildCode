using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Abstractions.Security;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.Auth.Register.Public;

public enum RegisterResult
{
    Created,
    EmailAlreadyExists,
    MemberRoleMissing
}

public sealed class RegisterHandler(
    IAppDbContext db,
    IPasswordHasher passwordHasher)
{
    public async Task<RegisterResult> HandleAsync(
        RegisterCommand command,
        CancellationToken cancellationToken)
    {
        var email = command.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        if (await EmailExistsAsync(normalizedEmail, cancellationToken))
            return RegisterResult.EmailAlreadyExists;

        var memberRoleId = await db.Roles
            .Where(role => role.Key == "Member")
            .Select(role => (Guid?)role.Id)
            .SingleOrDefaultAsync(cancellationToken);

        if (memberRoleId is not Guid roleId)
            return RegisterResult.MemberRoleMissing;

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
            RoleId = roleId
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // A concurrent registration may have saved the same email first.
            if (await EmailExistsAsync(normalizedEmail, cancellationToken))
                return RegisterResult.EmailAlreadyExists;

            throw;
        }

        return RegisterResult.Created;
    }

    private Task<bool> EmailExistsAsync(
        string normalizedEmail,
        CancellationToken cancellationToken) =>
        db.Accounts.AnyAsync(
            account => account.NormalizedEmail == normalizedEmail,
            cancellationToken);
}
