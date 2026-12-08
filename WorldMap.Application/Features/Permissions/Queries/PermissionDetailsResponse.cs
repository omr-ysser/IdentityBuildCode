namespace WorldMap.Application.Features.Permissions.Queries;

public sealed record PermissionDetailsResponse(
    Guid Id,
    string Key,
    string Name,
    DateTimeOffset? DeletedAtUtc,
    Guid? DeletedByAccountId);