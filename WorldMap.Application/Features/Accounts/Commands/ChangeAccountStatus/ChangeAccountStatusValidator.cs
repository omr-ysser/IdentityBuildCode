using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;

namespace WorldMap.Application.Features.Accounts.Commands.ChangeAccountStatus;

public sealed class ChangeAccountStatusValidator
    : AbstractValidator<ChangeAccountStatusCommand>
{
    public ChangeAccountStatusValidator()
    {
        RuleFor(command => command.AccountId)
            .NotEmpty()
            .WithMessage("Account ID is required.");

        RuleFor(command => command.IsActive)
            .NotNull()
            .WithMessage("IsActive is required.");
    }
}
