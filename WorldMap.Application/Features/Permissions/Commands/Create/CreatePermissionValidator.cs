using FluentValidation;

namespace WorldMap.Application.Features.Permissions.Commands.Create;

public sealed class CreatePermissionValidator
    : AbstractValidator<CreatePermissionCommand>
{
    public CreatePermissionValidator()
    {
        RuleFor(command => command.Key)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(80)
            .Matches(@"\A[A-Za-z][A-Za-z0-9]*(\.[A-Za-z][A-Za-z0-9]*)+\z")
            .WithMessage("Use a permission key such as Countries.Edit.");

        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}