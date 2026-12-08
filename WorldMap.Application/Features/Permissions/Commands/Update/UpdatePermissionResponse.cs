namespace WorldMap.Application.Features.Permissions.Commands.Update;

public enum UpdatePermissionStatus
{
    Updated,
    Forbidden,
    NotFound
}

public sealed record UpdatePermissionResponse(
    Guid Id,
    string Key,
    string Name);

public sealed record UpdatePermissionResult(
    UpdatePermissionStatus Status,
    UpdatePermissionResponse? Permission = null);