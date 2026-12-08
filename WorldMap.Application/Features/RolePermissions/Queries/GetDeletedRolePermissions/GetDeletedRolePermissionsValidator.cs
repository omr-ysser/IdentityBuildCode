using FluentValidation;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetDeletedRolePermissions;

public sealed class GetDeletedRolePermissionsValidator
    : AbstractValidator<GetDeletedRolePermissionsQuery>
{
    public GetDeletedRolePermissionsValidator()
    {
        RuleFor(query => query.RoleId)
            .NotEmpty()
            .WithMessage("Role ID is required.");
    }
}