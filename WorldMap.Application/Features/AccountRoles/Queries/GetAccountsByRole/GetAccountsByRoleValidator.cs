using FluentValidation;

namespace WorldMap.Application.Features.AccountRoles.Queries.GetAccountsByRole;

public sealed class GetAccountsByRoleValidator
    : AbstractValidator<GetAccountsByRoleQuery>
{
    public GetAccountsByRoleValidator()
    {
        RuleFor(query => query.RoleId)
            .NotEmpty()
            .WithMessage("Role ID is required.");

        RuleFor(query => query.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page must be at least 1.");

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100.");

        RuleFor(query => query)
            .Must(query => ((long)query.Page - 1) * query.PageSize <= int.MaxValue)
            .When(query => query.Page > 0 && query.PageSize is >= 1 and <= 100)
            .WithName("Page")
            .WithMessage("The requested page is too far from the start.");
    }
}