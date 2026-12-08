namespace WorldMap.Application.Features.Permissions.Commands.Restore;

public enum RestorePermissionStatus
{
    Restored,
    AlreadyActive,
    Forbidden,
    NotFound
}

public sealed record RestorePermissionResponse(RestorePermissionStatus Status);