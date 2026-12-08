namespace WorldMap.Application.Authorization;

public static class PermissionCatalog
{
    public const string AccountsManageOwn = "Accounts.ManageOwn";
    public const string AccountsView = "Accounts.View";
    public const string AccountsCreate = "Accounts.Create";
    public const string AccountsUpdate = "Accounts.Update";
    public const string AccountsChangeStatus = "Accounts.ChangeStatus";
    public const string AccountsDelete = "Accounts.Delete";

    public const string RolesAssign = "Roles.Assign";
    public const string RolesAssignPrivileged = "Roles.AssignPrivileged";

    public const string ContentPublish = "Content.Publish";

    public static IReadOnlyList<PermissionDefinition> All { get; } =
    [
        new(
            AccountsManageOwn,
            "Manage Own Account",
            ["Member", "Contributor", "Editor", "Admin", "SuperAdmin"]),

        new(
            AccountsView,
            "View Accounts",
            ["Admin", "SuperAdmin"]),

        new(
            AccountsCreate,
            "Create Accounts",
            ["Admin", "SuperAdmin"]),

        new(
            AccountsUpdate,
            "Update Account Profile",
            ["Admin", "SuperAdmin"]),

        new(
            AccountsChangeStatus,
            "Change Account Status",
            ["Admin", "SuperAdmin"]),

        new(
            AccountsDelete,
            "Delete Accounts",
            ["Admin", "SuperAdmin"]),

        new(
            RolesAssign,
            "Assign Roles",
            ["Admin", "SuperAdmin"]),

        new(
            RolesAssignPrivileged,
            "Assign Admin and Super Admin Roles",
            ["SuperAdmin"]),

        new(
            ContentPublish,
            "Publish Content",
            ["Editor"])
    ];
}

public sealed record PermissionDefinition(
    string Key,
    string Name,
    IReadOnlyList<string> RoleKeys);