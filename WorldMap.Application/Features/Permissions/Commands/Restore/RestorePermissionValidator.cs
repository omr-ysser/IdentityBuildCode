using FluentValidation;

namespace WorldMap.Application.Features.Permissions.Commands.Restore;

public sealed class RestorePermissionValidator
    : AbstractValidator<RestorePermissionCommand>
{
    public RestorePermissionValidator()
    {
        RuleFor(command => command.PermissionId)
            .NotEmpty()
            .WithMessage("Permission ID must not be empty.");
    }
}