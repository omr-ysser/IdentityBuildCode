using FluentValidation;

namespace WorldMap.Application.Features.AccountRoles.Commands.AssignAccountRole;

public sealed class AssignAccountRoleValidator
    : AbstractValidator<AssignAccountRoleCommand>
{
    public AssignAccountRoleValidator()
    {
        RuleFor(command => command.AccountId)
            .NotEmpty()
            .WithMessage("AccountId is required.");

        RuleFor(command => command.RoleId)
            .NotEmpty()
            .WithMessage("RoleId is required.");
    }
}