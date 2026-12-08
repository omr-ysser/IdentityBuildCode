namespace WorldMap.Application.Features.Auth.Register.Managed;

public sealed record CreateManagedAccountCommand(
    string Email,
    string Password,
    string RoleKey);