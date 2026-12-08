namespace WorldMap.Domain.Entities;

// AuthSession.cs
public sealed class AuthSession
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? RevokedAtUtc { get; set; }
}

// RefreshCredential.cs

// EmailChangeChallenge.cs
public sealed class EmailChangeChallenge
{
    public Guid AccountId { get; set; }
    public required string TargetEmail { get; set; }
    public required string Digest { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
}
