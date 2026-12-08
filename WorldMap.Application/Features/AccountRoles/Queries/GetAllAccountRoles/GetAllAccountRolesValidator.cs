using FluentValidation;

namespace WorldMap.Application.Features.AccountRoles.Queries.GetAllAccountRoles;

public sealed class GetAllAccountRolesValidator
    : AbstractValidator<GetAllAccountRolesQuery>
{
    private static readonly HashSet<string> SortFields =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "fullName", "email", "createdAt", "role"
        };

    private static readonly HashSet<string> SortDirections =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "asc", "desc"
        };

    public GetAllAccountRolesValidator()
    {
        RuleFor(query => query.Search).MaximumLength(200);
        RuleFor(query => query.AccountSearch).MaximumLength(200);
        RuleFor(query => query.RoleSearch).MaximumLength(200);

        RuleFor(query => query.RoleId)
            .Must(roleId => roleId != Guid.Empty)
            .WithMessage("Role ID must not be empty.");

        RuleFor(query => query.SortBy)
            .Must(value => value is not null && SortFields.Contains(value.Trim()))
            .WithMessage("SortBy must be fullName, email, createdAt, or role.");

        RuleFor(query => query.SortDirection)
            .Must(value => value is not null && SortDirections.Contains(value.Trim()))
            .WithMessage("SortDirection must be asc or desc.");

        RuleFor(query => query.Page).GreaterThanOrEqualTo(1);
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);

        RuleFor(query => query.Page)
            .Must((query, page) => ((long)page - 1) * query.PageSize <= int.MaxValue)
            .When(query => query.Page >= 1 && query.PageSize is >= 1 and <= 100)
            .WithMessage("The requested page is too far from the start.");
    }
}