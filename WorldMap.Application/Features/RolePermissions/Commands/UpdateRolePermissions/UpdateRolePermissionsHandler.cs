using System;
using System.Threading;
using System.Threading.Tasks;

namespace WorldMap.Application.Features.RolePermissions.Commands.UpdateRolePermissions;

public sealed class UpdateRolePermissionsHandler(RolePermissionWriter writer)
{
    public async Task<UpdateRolePermissionsResult> HandleAsync(
        Guid actorAccountId,
        UpdateRolePermissionsCommand command,
        CancellationToken cancellationToken)
    {
        var permissionIds = command.PermissionIds
            ?? throw new ArgumentException(
                "Permission IDs are required.",
                nameof(command));

        var result = await writer.ReplaceSelectionAsync(
            actorAccountId,
            command.RoleId,
            permissionIds,
            cancellationToken);

        return result switch
        {
            RolePermissionWriteResult.Success =>
                UpdateRolePermissionsResult.Success,

            RolePermissionWriteResult.Forbidden =>
                UpdateRolePermissionsResult.Forbidden,

            RolePermissionWriteResult.RoleNotFound =>
                UpdateRolePermissionsResult.RoleNotFound,

            RolePermissionWriteResult.PermissionsNotFound =>
                UpdateRolePermissionsResult.PermissionsNotFound,

            RolePermissionWriteResult.ConcurrentChange =>
                UpdateRolePermissionsResult.ConcurrentChange,

            _ => throw new InvalidOperationException(
                "Unexpected update role permissions result.")
        };
    }
}