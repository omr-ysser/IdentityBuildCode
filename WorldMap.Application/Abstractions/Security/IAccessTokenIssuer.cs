namespace WorldMap.Application.Abstractions.Security;

public sealed record IssuedAccessToken(
    string Value,
    DateTimeOffset ExpiresAtUtc);

public interface IAccessTokenIssuer
{
    IssuedAccessToken Issue(
        Guid accountId,
        Guid sessionId,
        IReadOnlyCollection<string> roles,
        IReadOnlyCollection<string> permissions);
}