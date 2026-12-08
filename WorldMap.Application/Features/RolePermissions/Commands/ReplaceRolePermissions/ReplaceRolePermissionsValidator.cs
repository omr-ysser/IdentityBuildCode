using System.Linq;
using FluentValidation;

namespace WorldMap.Application.Features.RolePermissions.Commands.ReplaceRolePermissions;

public sealed class ReplaceRolePermissionsValidator
    : AbstractValidator<ReplaceRolePermissionsCommand>
{
    public ReplaceRolePermissionsValidator()
    {
        RuleFor(command => command.RoleId)
            .NotEmpty()
            .WithMessage("Role ID is required.");

        RuleFor(command => command.Replacements)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("At least one replacement is required.")
            .Must(replacements => replacements
                .Select(item => item.OldPermissionId)
                .Distinct()
                .Count() == replacements.Count)
            .WithMessage("Old permission IDs must be unique.");

        RuleFor(command => command.Replacements)
            .Must(replacements => replacements
                .Select(item => item.NewPermissionId)
                .Distinct()
                .Count() == replacements.Count)
            .WithMessage("New permission IDs must be unique.");

        RuleForEach(command => command.Replacements)
            .ChildRules(replacement =>
            {
                replacement.RuleFor(item => item.OldPermissionId)
                    .NotEmpty()
                    .WithMessage("Old permission ID must not be empty.");

                replacement.RuleFor(item => item.NewPermissionId)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .WithMessage("New permission ID must not be empty.")
                    .NotEqual(item => item.OldPermissionId)
                    .WithMessage("Old and new permission IDs must be different.");
            });
    }
}