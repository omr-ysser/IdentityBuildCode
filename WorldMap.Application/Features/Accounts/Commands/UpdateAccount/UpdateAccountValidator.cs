using FluentValidation;

namespace WorldMap.Application.Features.Accounts.Commands.UpdateAccount;

public sealed class UpdateAccountValidator
    : AbstractValidator<UpdateAccountCommand>
{
    public UpdateAccountValidator()
    {
        RuleFor(command => command.AccountId)
            .NotEmpty()
            .WithMessage("Account ID is required.");

        RuleFor(command => command.FullName)
            .NotEmpty()
            .WithMessage("Full name is required.")
            .MaximumLength(150)
            .WithMessage("Full name must be 150 characters or fewer.");
    }
}