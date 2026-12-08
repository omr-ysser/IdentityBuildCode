using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;

namespace WorldMap.Application.Features.Auth.Register.Managed;

public sealed class CreateManagedAccountValidator
    : AbstractValidator<CreateManagedAccountCommand>
{
    public CreateManagedAccountValidator()
    {
        RuleFor(command => command.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(254)
            .EmailAddress();

        RuleFor(command => command.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(15)
            .MaximumLength(128);

        RuleFor(command => command.RoleKey)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(80);
    }
}
