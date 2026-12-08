using FluentValidation;

namespace WorldMap.Application.Features.AccountRoles.Commands.ReplaceAccountRoles;

public sealed class ReplaceAccountRolesValidator
    : AbstractValidator<ReplaceAccountRolesCommand>
{
    public ReplaceAccountRolesValidator()
    {
        RuleFor(command => command.AccountId)
            .NotEmpty()
            .WithMessage("Account ID is required.");

        RuleFor(command => command.Replacements)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Send at least one replacement.")
            .Must(items => HasUniqueIds(items, item => item.OldRoleId))
            .WithMessage("Each old role ID can appear only once.")
            .Must(items => HasUniqueIds(items, item => item.NewRoleId))
            .WithMessage("Each new role ID can appear only once.");

        RuleForEach(command => command.Replacements)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("A role replacement is required.")
            .ChildRules(replacement =>
            {
                replacement.RuleFor(item => item!.OldRoleId)
                    .NotEmpty()
                    .WithMessage("Old role ID is required.");

                replacement.RuleFor(item => item!.NewRoleId)
                    .NotEmpty()
                    .WithMessage("New role ID is required.")
                    .NotEqual(item => item!.OldRoleId)
                    .WithMessage("The new role must differ from the old role.");
            });
    }

    private static bool HasUniqueIds(
        IEnumerable<AccountRoleReplacement?> replacements,
        Func<AccountRoleReplacement, Guid> selectId)
    {
        var ids = replacements
            .OfType<AccountRoleReplacement>()
            .Select(selectId)
            .ToArray();

        return ids.Distinct().Count() == ids.Length;
    }
}