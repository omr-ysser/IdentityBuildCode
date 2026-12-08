using FluentValidation;

namespace WorldMap.Application.Features.Permissions.Commands.Update;

public sealed class UpdatePermissionValidator
    : AbstractValidator<UpdatePermissionCommand>
{
    public UpdatePermissionValidator()
    {
        RuleFor(command => command.PermissionId)
            .NotEmpty()
            .WithMessage("Permission ID must not be empty.");

        RuleFor(command => command.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Permission name is required.")
            .MaximumLength(100);
    }
}