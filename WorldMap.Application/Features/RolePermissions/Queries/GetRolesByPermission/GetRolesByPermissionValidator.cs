using FluentValidation;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetRolesByPermission;

public sealed class GetRolesByPermissionValidator
    : AbstractValidator<GetRolesByPermissionQuery>
{
    public GetRolesByPermissionValidator()
    {
        RuleFor(query => query.PermissionId)
            .NotEmpty()
            .WithMessage("Permission ID is required.");

        RuleFor(query => query.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page must be greater than or equal to 1.");

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100.");

        RuleFor(query => query.Page)
            .Must((query, page) =>
                ((long)page - 1) * query.PageSize <= int.MaxValue)
            .When(query => query.Page >= 1 && query.PageSize is >= 1 and <= 100)
            .WithMessage("The requested page is too large.");
    }
}