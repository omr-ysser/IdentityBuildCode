using System;
using System.Threading;
using System.Threading.Tasks;

namespace WorldMap.Application.Features.RolePermissions.Commands.AddRolePermissions;

public sealed class AddRolePermissionsHandler(RolePermissionWriter writer)
{
    public async Task<AddRolePermissionsResult> HandleAsync(
        Guid actorAccountId,
        AddRolePermissionsCommand command,
        CancellationToken cancellationToken)
    {
        var result = await writer.WriteAsync(
            actorAccountId,
            command.RoleId,
            command.PermissionIds,
            requireNoActivePermissions: false,
            cancellationToken: cancellationToken);

        return result switch
        {
            RolePermissionWriteResult.Success => AddRolePermissionsResult.Success,
            RolePermissionWriteResult.Forbidden => AddRolePermissionsResult.Forbidden,
            RolePermissionWriteResult.RoleNotFound => AddRolePermissionsResult.RoleNotFound,
            RolePermissionWriteResult.PermissionsNotFound =>
                AddRolePermissionsResult.PermissionsNotFound,
            RolePermissionWriteResult.ConcurrentChange =>
                AddRolePermissionsResult.ConcurrentChange,

            _ => throw new InvalidOperationException(
                "Unexpected add role permissions result.")
        };
    }
}