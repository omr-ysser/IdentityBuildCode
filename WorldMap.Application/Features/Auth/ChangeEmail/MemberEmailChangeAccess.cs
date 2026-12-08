using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;

namespace WorldMap.Application.Features.Auth.ChangeEmail;

internal static class MemberEmailChangeAccess
{
    internal static async Task<bool> IsAllowedAsync(
        IAppDbContext db,
        Guid accountId,
        CancellationToken cancellationToken)
    {
        var roles = await (
            from link in db.AccountRoles
            join role in db.Roles on link.RoleId equals role.Id
            where link.AccountId == accountId
            select role.Key)
            .ToArrayAsync(cancellationToken);

        return roles is ["Member"];
    }
}
