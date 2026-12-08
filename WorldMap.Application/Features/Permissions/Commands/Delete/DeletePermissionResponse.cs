namespace WorldMap.Application.Features.Permissions.Delete;

public enum DeletePermissionStatus
{
    Deleted,
    NotFound,
    Protected
}

public sealed record DeletePermissionResponse(DeletePermissionStatus Status);