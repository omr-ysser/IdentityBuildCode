using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;

namespace WorldMap.Application.Features.Roles.Commands.CreateRole;

public sealed class CreateRoleValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleValidator()
    {
        RuleFor(command => command.Key)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(80)
            .Matches(@"\A[A-Za-z][A-Za-z0-9]*\z")
            .WithMessage(
                "The role key must start with a letter and contain only letters and digits.");

        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
