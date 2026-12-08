using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;

namespace WorldMap.Application.Features.Auth.ChangeEmail.Managed;

public sealed class ChangeManagedEmailValidator
    : AbstractValidator<ChangeManagedEmailCommand>
{
    public ChangeManagedEmailValidator()
    {
        RuleFor(command => command.NewEmail)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(254)
            .EmailAddress();
    }
}
