using FluentValidation;

namespace WorldMap.Application.Features.AccountRoles.Queries.GetAccountRoles;

public sealed class GetAccountRolesValidator
    : AbstractValidator<GetAccountRolesQuery>
{
    public GetAccountRolesValidator()
    {
        RuleFor(query => query.AccountId)
            .NotEmpty()
            .WithMessage("Account ID is required.");
    }
}