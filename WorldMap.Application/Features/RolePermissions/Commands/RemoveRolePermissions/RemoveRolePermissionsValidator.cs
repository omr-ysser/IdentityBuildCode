using System.Linq;
using FluentValidation;

namespace WorldMap.Application.Features.RolePermissions.Commands.RemoveRolePermissions;

public sealed class RemoveRolePermissionsValidator
    : AbstractValidator<RemoveRolePermissionsCommand>
{
    public RemoveRolePermissionsValidator()
    {
        RuleFor(command => command.RoleId)
            .NotEmpty()
            .WithMessage("Role ID is required.");

        RuleFor(command => command.PermissionIds)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("At least one permission ID is required.")
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Permission IDs must be unique.");

        RuleForEach(command => command.PermissionIds)
            .NotEmpty()
            .WithMessage("Permission ID must not be empty.");
    }
}