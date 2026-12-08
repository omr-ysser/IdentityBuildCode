using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;

namespace WorldMap.Application.Features.Auth.ChangePassword;

public sealed class ChangePasswordValidator
    : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator()
    {
        RuleFor(command => command.CurrentPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(128);

        RuleFor(command => command.NewPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(15)
            .MaximumLength(128)
            .NotEqual(command => command.CurrentPassword)
            .WithMessage("The new password must differ from the current password.");
    }
}
