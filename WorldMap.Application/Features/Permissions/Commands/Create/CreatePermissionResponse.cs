namespace WorldMap.Application.Features.Permissions.Commands.Create;

public sealed record CreatePermissionResponse(
    Guid Id,
    string Key,
    string Name);