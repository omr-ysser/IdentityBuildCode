using FluentValidation;

namespace WorldMap.Application.Features.Accounts.Commands.DeleteAccount;

public sealed class DeleteAccountValidator
    : AbstractValidator<DeleteAccountCommand>
{
    public DeleteAccountValidator()
    {
        RuleFor(command => command.AccountId)
            .NotEmpty()
            .WithMessage("Account ID is required.");
    }
}
