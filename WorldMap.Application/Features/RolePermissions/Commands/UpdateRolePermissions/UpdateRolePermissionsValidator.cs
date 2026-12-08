using System.Linq;
using FluentValidation;

namespace WorldMap.Application.Features.RolePermissions.Commands.UpdateRolePermissions;

public sealed class UpdateRolePermissionsValidator
    : AbstractValidator<UpdateRolePermissionsCommand>
{
    public UpdateRolePermissionsValidator()
    {
        RuleFor(command => command.RoleId)
            .NotEmpty()
            .WithMessage("Role ID is required.");

        RuleFor(command => command.PermissionIds)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Permission IDs are required. Use an empty array to clear the selection.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("Permission IDs must be unique.");

        RuleForEach(command => command.PermissionIds!)
            .NotEmpty()
            .WithMessage("Permission ID must not be empty.")
            .When(command => command.PermissionIds is not null);
    }
}