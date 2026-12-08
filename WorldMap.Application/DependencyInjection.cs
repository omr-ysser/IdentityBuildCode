using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using WorldMap.Application.Features.AccountRoles.Commands.AddAccountRole;
using WorldMap.Application.Features.AccountRoles.Commands.AssignAccountRole;
using WorldMap.Application.Features.AccountRoles.Commands.RemoveAccountRoles;
using WorldMap.Application.Features.AccountRoles.Commands.ReplaceAccountRoles;
using WorldMap.Application.Features.AccountRoles.Commands.RestoreAccountRoles;
using WorldMap.Application.Features.AccountRoles.Commands.UpdateAccountRoles;
using WorldMap.Application.Features.AccountRoles.Queries.GetAccountRoles;
using WorldMap.Application.Features.AccountRoles.Queries.GetAccountsByRole;
using WorldMap.Application.Features.AccountRoles.Queries.GetAllAccountRoles;
using WorldMap.Application.Features.Accounts.Commands.ChangeAccountStatus;
using WorldMap.Application.Features.Accounts.Commands.DeleteAccount;
using WorldMap.Application.Features.Accounts.Commands.UpdateAccount;
using WorldMap.Application.Features.Accounts.Queries;
using WorldMap.Application.Features.Accounts.Queries.GetAll;
using WorldMap.Application.Features.Accounts.Queries.GetById;
using WorldMap.Application.Features.Auth.ChangeEmail;
using WorldMap.Application.Features.Auth.ChangeEmail.Managed;
using WorldMap.Application.Features.Auth.ChangePassword;
using WorldMap.Application.Features.Auth.Login;
using WorldMap.Application.Features.Auth.Logout;
using WorldMap.Application.Features.Auth.Refresh;
using WorldMap.Application.Features.Auth.Register.Managed;
using WorldMap.Application.Features.Auth.Register.Public;
using WorldMap.Application.Features.Auth.Sessions;
using WorldMap.Application.Features.Permissions.Commands.Create;
using WorldMap.Application.Features.Permissions.Commands.Restore;
using WorldMap.Application.Features.Permissions.Commands.Update;
using WorldMap.Application.Features.Permissions.Delete;
using WorldMap.Application.Features.Permissions.Queries.GetAll;
using WorldMap.Application.Features.Permissions.Queries.GetById;
using WorldMap.Application.Features.RolePermissions;
using WorldMap.Application.Features.RolePermissions.Commands.AddRolePermissions;
using WorldMap.Application.Features.RolePermissions.Commands.AssignRolePermissions;
using WorldMap.Application.Features.RolePermissions.Commands.RemoveRolePermissions;
using WorldMap.Application.Features.RolePermissions.Commands.ReplaceRolePermissions;
using WorldMap.Application.Features.RolePermissions.Commands.RestoreRolePermissions;
using WorldMap.Application.Features.RolePermissions.Commands.UpdateRolePermissions;
using WorldMap.Application.Features.RolePermissions.Queries.GetAllRolePermissions;
using WorldMap.Application.Features.RolePermissions.Queries.GetDeletedRolePermissions;
using WorldMap.Application.Features.RolePermissions.Queries.GetRolePermissions;
using WorldMap.Application.Features.RolePermissions.Queries.GetRolesByPermission;
using WorldMap.Application.Features.Roles.Commands.CreateRole;
using WorldMap.Application.Features.Roles.Commands.DeleteRole;
using WorldMap.Application.Features.Roles.Commands.RestoreRole;
using WorldMap.Application.Features.Roles.Commands.UpdateRole;
using WorldMap.Application.Features.Roles.Queries.GetAll;
using WorldMap.Application.Features.Roles.Queries.GetById;

namespace WorldMap.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<RegisterHandler>();
        services.AddScoped<IValidator<RegisterCommand>, RegisterCommandValidator>();

        services.AddScoped<CreateManagedAccountHandler>();
        services.AddScoped<
            IValidator<CreateManagedAccountCommand>,
            CreateManagedAccountValidator>();

        services.AddScoped<AuthResponseFactory>();

        services.AddScoped<LoginHandler>();
        services.AddScoped<IValidator<LoginCommand>, LoginValidator>();

        services.AddScoped<RefreshHandler>();
        services.AddScoped<IValidator<RefreshCommand>, RefreshValidator>();

        services.AddScoped<LogoutHandler>();

        services.AddScoped<RequestEmailChangeHandler>();
        services.AddScoped<
            IValidator<RequestEmailChangeCommand>,
            RequestEmailChangeValidator>();

        services.AddScoped<ChangeManagedEmailHandler>();
        services.AddScoped<
            IValidator<ChangeManagedEmailCommand>,
            ChangeManagedEmailValidator>();

        services.AddScoped<ChangePasswordHandler>();
        services.AddScoped<
            IValidator<ChangePasswordCommand>,
            ChangePasswordValidator>();

        services.AddScoped<AccountReadScope>();
        services.AddScoped<AccountResponseReader>();
        services.AddScoped<ListAccountsHandler>();
        services.AddScoped<GetAccountByIdHandler>();

        services.AddScoped<UpdateAccountHandler>();
        services.AddScoped<IValidator<UpdateAccountCommand>, UpdateAccountValidator>();

        services.AddScoped<DeleteAccountHandler>();
        services.AddScoped<IValidator<DeleteAccountCommand>, DeleteAccountValidator>();

        services.AddScoped<ChangeAccountStatusHandler>();
        services.AddScoped<
            IValidator<ChangeAccountStatusCommand>,
            ChangeAccountStatusValidator>();

        services.AddScoped<AssignAccountRoleHandler>();
        services.AddScoped<
            IValidator<AssignAccountRoleCommand>,
            AssignAccountRoleValidator>();

        services.AddScoped<AddAccountRoleHandler>();
        services.AddScoped<
            IValidator<AddAccountRoleCommand>,
            AddAccountRoleValidator>();

        services.AddScoped<UpdateAccountRolesHandler>();
        services.AddScoped<
            IValidator<UpdateAccountRolesCommand>,
            UpdateAccountRolesValidator>();

        services.AddScoped<RemoveAccountRolesHandler>();
        services.AddScoped<
            IValidator<RemoveAccountRolesCommand>,
            RemoveAccountRolesValidator>();

        services.AddScoped<GetAccountRolesHandler>();
        services.AddScoped<
            IValidator<GetAccountRolesQuery>,
            GetAccountRolesValidator>();

        services.AddScoped<GetAccountsByRoleHandler>();
        services.AddScoped<
            IValidator<GetAccountsByRoleQuery>,
            GetAccountsByRoleValidator>();

        services.AddScoped<GetAllAccountRolesHandler>();
        services.AddScoped<
            IValidator<GetAllAccountRolesQuery>,
            GetAllAccountRolesValidator>();

        services.AddScoped<ReplaceAccountRolesHandler>();
        services.AddScoped<
            IValidator<ReplaceAccountRolesCommand>,
            ReplaceAccountRolesValidator>();

        services.AddScoped<RestoreAccountRolesHandler>();
        services.AddScoped<
            IValidator<RestoreAccountRolesCommand>,
            RestoreAccountRolesValidator>();

        services.AddScoped<CreateRoleHandler>();
        services.AddScoped<IValidator<CreateRoleCommand>, CreateRoleValidator>();

        services.AddScoped<DeleteRoleHandler>();

        services.AddScoped<UpdateRoleHandler>();
        services.AddScoped<IValidator<UpdateRoleCommand>, UpdateRoleValidator>();

        services.AddScoped<RestoreRoleHandler>();

        services.AddScoped<GetRoleByIdHandler>();
        services.AddScoped<GetAllRolesHandler>();

        services.AddScoped<CreatePermissionHandler>();
        services.AddScoped<
            IValidator<CreatePermissionCommand>,
            CreatePermissionValidator>();

        services.AddScoped<UpdatePermissionHandler>();
        services.AddScoped<
            IValidator<UpdatePermissionCommand>,
            UpdatePermissionValidator>();

        services.AddScoped<DeletePermissionHandler>();
        services.AddScoped<
            IValidator<DeletePermissionCommand>,
            DeletePermissionValidator>();

        services.AddScoped<RestorePermissionHandler>();
        services.AddScoped<
            IValidator<RestorePermissionCommand>,
            RestorePermissionValidator>();

        services.AddScoped<GetAllPermissionsHandler>();
        services.AddScoped<GetPermissionByIdHandler>();
        services.AddScoped<
            IValidator<GetAllPermissionsQuery>,
            GetAllPermissionsValidator>();

        services.AddScoped<RolePermissionWriter>();

        services.AddScoped<AssignRolePermissionsHandler>();
        services.AddScoped<
            IValidator<AssignRolePermissionsCommand>,
            AssignRolePermissionsValidator>();

        services.AddScoped<AddRolePermissionsHandler>();
        services.AddScoped<
            IValidator<AddRolePermissionsCommand>,
            AddRolePermissionsValidator>();

        services.AddScoped<GetRolePermissionsHandler>();
        services.AddScoped<
            IValidator<GetRolePermissionsQuery>,
            GetRolePermissionsValidator>();

        services.AddScoped<UpdateRolePermissionsHandler>();
        services.AddScoped<
            IValidator<UpdateRolePermissionsCommand>,
            UpdateRolePermissionsValidator>();

        services.AddScoped<ReplaceRolePermissionsHandler>();
        services.AddScoped<
            IValidator<ReplaceRolePermissionsCommand>,
            ReplaceRolePermissionsValidator>();

        services.AddScoped<RemoveRolePermissionsHandler>();
        services.AddScoped<
            IValidator<RemoveRolePermissionsCommand>,
            RemoveRolePermissionsValidator>();

        services.AddScoped<GetDeletedRolePermissionsHandler>();
        services.AddScoped<
            IValidator<GetDeletedRolePermissionsQuery>,
            GetDeletedRolePermissionsValidator>();

        services.AddScoped<RestoreRolePermissionsHandler>();
        services.AddScoped<
            IValidator<RestoreRolePermissionsCommand>,
            RestoreRolePermissionsValidator>();

        services.AddScoped<GetRolesByPermissionHandler>();
        services.AddScoped<
            IValidator<GetRolesByPermissionQuery>,
            GetRolesByPermissionValidator>();

        services.AddScoped<GetAllRolePermissionsHandler>();
        services.AddScoped<
            IValidator<GetAllRolePermissionsQuery>,
            GetAllRolePermissionsValidator>();

        return services;
    }
}