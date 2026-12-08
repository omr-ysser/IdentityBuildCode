using System;
using System.Threading;
using System.Threading.Tasks;

namespace WorldMap.Application.Features.RolePermissions.Commands.RemoveRolePermissions;

public sealed class RemoveRolePermissionsHandler(RolePermissionWriter writer)
{
    public async Task<RemoveRolePermissionsResult> HandleAsync(
        Guid actorAccountId,
        RemoveRolePermissionsCommand command,
        CancellationToken cancellationToken)
    {
        var result = await writer.RemoveAsync(
            actorAccountId,
            command.RoleId,
            command.PermissionIds,
            cancellationToken);

        return result switch
        {
            RolePermissionWriteResult.Success =>
                RemoveRolePermissionsResult.Success,

            RolePermissionWriteResult.Forbidden =>
                RemoveRolePermissionsResult.Forbidden,

            RolePermissionWriteResult.RoleNotFound =>
                RemoveRolePermissionsResult.RoleNotFound,

            RolePermissionWriteResult.PermissionsNotFound =>
                RemoveRolePermissionsResult.PermissionsNotFound,

            RolePermissionWriteResult.SourceAssignmentNotFound =>
                RemoveRolePermissionsResult.AssignmentNotFound,

            RolePermissionWriteResult.ConcurrentChange =>
                RemoveRolePermissionsResult.ConcurrentChange,

            _ => throw new InvalidOperationException(
                "Unexpected remove role permissions result.")
        };
    }
}