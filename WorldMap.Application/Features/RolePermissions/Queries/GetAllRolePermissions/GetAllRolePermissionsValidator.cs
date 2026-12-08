using System;
using FluentValidation;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetAllRolePermissions;

public sealed class GetAllRolePermissionsValidator
    : AbstractValidator<GetAllRolePermissionsQuery>
{
    public GetAllRolePermissionsValidator()
    {
        RuleFor(query => query.PermissionId)
            .Must(id => id != Guid.Empty)
            .WithMessage("Permission ID must not be empty.");

        RuleFor(query => query.CreatedToUtc)
            .Must((query, to) =>
                !query.CreatedFromUtc.HasValue
                || !to.HasValue
                || to.Value >= query.CreatedFromUtc.Value)
            .WithMessage("CreatedToUtc must be on or after CreatedFromUtc.");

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

        RuleFor(query => query.SortBy)
            .Must(value => value?.Trim().ToLowerInvariant() is
                "rolename" or "rolekey" or "createdatutc" or "permissionname")
            .WithMessage(
                "Sort by must be roleName, roleKey, createdAtUtc, or permissionName.");

        RuleFor(query => query.SortDirection)
            .Must(value => value?.Trim().ToLowerInvariant() is "asc" or "desc")
            .WithMessage("Sort direction must be asc or desc.");
    }
}