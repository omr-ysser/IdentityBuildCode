namespace WorldMap.Application.Features.Permissions.Commands.Update;

public sealed record UpdatePermissionCommand(
    Guid PermissionId,
    string Name);