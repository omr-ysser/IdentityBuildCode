using FluentValidation;
using WorldMap.Application.Features.Auth.Sessions;

namespace WorldMap.Application.Features.Auth.Refresh;

public sealed class RefreshValidator : AbstractValidator<RefreshCommand>
{
    public RefreshValidator()
    {
        RuleFor(command => command.RefreshToken)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Length(RefreshTokenGenerator.Length)
            .Matches(@"\A[0-9A-F]+\z");
    }
}