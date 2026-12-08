using FluentValidation;

namespace WorldMap.Application.Features.AccountRoles.Commands.AddAccountRole;

public sealed class AddAccountRoleValidator
    : AbstractValidator<AddAccountRoleCommand>
{
    public AddAccountRoleValidator()
    {
        RuleFor(command => command.AccountId)
            .NotEmpty()
            .WithMessage("AccountId is required.");

        RuleFor(command => command.RoleId)
            .NotEmpty()
            .WithMessage("RoleId is required.");
    }
}