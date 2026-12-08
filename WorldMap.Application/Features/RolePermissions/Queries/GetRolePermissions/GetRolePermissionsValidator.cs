using FluentValidation;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetRolePermissions;

public sealed class GetRolePermissionsValidator
    : AbstractValidator<GetRolePermissionsQuery>
{
    public GetRolePermissionsValidator()
    {
        RuleFor(query => query.RoleId)
            .NotEmpty()
            .WithMessage("Role ID is required.");
    }
}