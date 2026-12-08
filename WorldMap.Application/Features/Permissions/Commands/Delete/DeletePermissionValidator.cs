using FluentValidation;

namespace WorldMap.Application.Features.Permissions.Delete;

public sealed class DeletePermissionValidator
    : AbstractValidator<DeletePermissionCommand>
{
    public DeletePermissionValidator()
    {
        RuleFor(command => command.PermissionId)
            .NotEmpty()
            .WithMessage("Permission ID must not be empty.");
    }
}