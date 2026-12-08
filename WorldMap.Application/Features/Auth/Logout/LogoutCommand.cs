namespace WorldMap.Application.Features.Auth.Logout;

public sealed record LogoutCommand(Guid AccountId, Guid SessionId);