using System;
using System.Threading;
using System.Threading.Tasks;

namespace WorldMap.Application.Features.RolePermissions.Commands.RestoreRolePermissions;

public sealed class RestoreRolePermissionsHandler(RolePermissionWriter writer)
{
    public async Task<RestoreRolePermissionsResult> HandleAsync(
        Guid actorAccountId,
        RestoreRolePermissionsCommand command,
        CancellationToken cancellationToken)
    {
        var result = await writer.RestoreAsync(
            actorAccountId,
            command.RoleId,
            command.PermissionIds,
            cancellationToken);

        return result switch
        {
            RolePermissionWriteResult.Success =>
                RestoreRolePermissionsResult.Success,

            RolePermissionWriteResult.Forbidden =>
                RestoreRolePermissionsResult.Forbidden,

            RolePermissionWriteResult.RoleNotFound =>
                RestoreRolePermissionsResult.RoleNotFound,

            RolePermissionWriteResult.PermissionsNotFound =>
                RestoreRolePermissionsResult.PermissionsNotFound,

            RolePermissionWriteResult.SourceAssignmentNotFound =>
                RestoreRolePermissionsResult.AssignmentNotFound,

            RolePermissionWriteResult.ConcurrentChange =>
                RestoreRolePermissionsResult.ConcurrentChange,

            _ => throw new InvalidOperationException(
                "Unexpected restore role permissions result.")
        };
    }
}