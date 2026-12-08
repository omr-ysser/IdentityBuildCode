using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;

namespace WorldMap.Application.Features.Auth.Logout;

public sealed class LogoutHandler(
    IAppDbContext db,
    TimeProvider timeProvider)
{
    public async Task HandleAsync(
        LogoutCommand command,
        CancellationToken cancellationToken)
    {
        var revokedAtUtc = timeProvider.GetUtcNow();

        await db.AuthSessions
            .Where(session =>
                session.Id == command.SessionId &&
                session.AccountId == command.AccountId &&
                session.RevokedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    session => session.RevokedAtUtc,
                    (DateTimeOffset?)revokedAtUtc),
                cancellationToken);
    }
}