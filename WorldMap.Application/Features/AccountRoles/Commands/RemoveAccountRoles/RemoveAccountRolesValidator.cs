using FluentValidation;

namespace WorldMap.Application.Features.AccountRoles.Commands.RemoveAccountRoles;

public sealed class RemoveAccountRolesValidator
    : AbstractValidator<RemoveAccountRolesCommand>
{
    public RemoveAccountRolesValidator()
    {
        RuleFor(command => command.AccountId)
            .NotEmpty()
            .WithMessage("Account ID is required.");

        RuleFor(command => command.RoleIds)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Send at least one role ID.")
            .Must(roleIds => roleIds.Distinct().Count() == roleIds.Count)
            .WithMessage("Role IDs must be unique.");

        RuleForEach(command => command.RoleIds)
            .NotEmpty()
            .WithMessage("Role ID must not be empty.");
    }
}