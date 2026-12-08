namespace WorldMap.Application.Features.Permissions.Commands.Create;

public sealed record CreatePermissionCommand(
    string Key,
    string Name);