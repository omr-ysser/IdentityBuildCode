using FluentValidation;

namespace WorldMap.Application.Features.Permissions.Queries.GetAll;

public sealed class GetAllPermissionsValidator
    : AbstractValidator<GetAllPermissionsQuery>
{
    public GetAllPermissionsValidator()
    {
        RuleFor(query => query.Search)
            .MaximumLength(100);

        RuleFor(query => query.Status)
            .Must(status => status is "active" or "deleted" or "all")
            .WithMessage("Status must be active, deleted, or all.");

        RuleFor(query => query.SortBy)
            .Must(sortBy => sortBy is "key" or "name")
            .WithMessage("SortBy must be key or name.");

        RuleFor(query => query.SortDirection)
            .Must(direction => direction is "asc" or "desc")
            .WithMessage("SortDirection must be asc or desc.");

        RuleFor(query => query.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(query => query.Page)
            .Must((query, page) =>
                ((long)page - 1) * query.PageSize <= int.MaxValue)
            .When(query => query.Page >= 1 && query.PageSize is >= 1 and <= 100)
            .WithMessage("The requested page offset is too large.");
    }
}