using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;

namespace WorldMap.Application.Features.Auth.ChangeEmail;

public sealed class RequestEmailChangeValidator
    : AbstractValidator<RequestEmailChangeCommand>
{
    public RequestEmailChangeValidator()
    {
        RuleFor(command => command.NewEmail)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(254)
            .EmailAddress();

        RuleFor(command => command.CurrentPassword)
            .NotEmpty()
            .MaximumLength(128);
    }
}