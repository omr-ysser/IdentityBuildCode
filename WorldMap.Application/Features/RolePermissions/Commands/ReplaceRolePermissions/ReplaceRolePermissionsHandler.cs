using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace WorldMap.Application.Features.RolePermissions.Commands.ReplaceRolePermissions;

public sealed class ReplaceRolePermissionsHandler(RolePermissionWriter writer)
{
    public async Task<ReplaceRolePermissionsResult> HandleAsync(
        Guid actorAccountId,
        ReplaceRolePermissionsCommand command,
        CancellationToken cancellationToken)
    {
        var result = await writer.ReplaceSelectedAsync(
            actorAccountId,
            command.RoleId,
            command.Replacements.Select(item => item.OldPermissionId).ToArray(),
            command.Replacements.Select(item => item.NewPermissionId).ToArray(),
            cancellationToken);

        return result switch
        {
            RolePermissionWriteResult.Success =>
                ReplaceRolePermissionsResult.Success,
            RolePermissionWriteResult.Forbidden =>
                ReplaceRolePermissionsResult.Forbidden,
            RolePermissionWriteResult.RoleNotFound =>
                ReplaceRolePermissionsResult.RoleNotFound,
            RolePermissionWriteResult.PermissionsNotFound =>
                ReplaceRolePermissionsResult.PermissionsNotFound,
            RolePermissionWriteResult.SourceAssignmentNotFound =>
                ReplaceRolePermissionsResult.SourceAssignmentNotFound,
            RolePermissionWriteResult.TargetAlreadyAssigned =>
                ReplaceRolePermissionsResult.TargetAlreadyAssigned,
            RolePermissionWriteResult.ConcurrentChange =>
                ReplaceRolePermissionsResult.ConcurrentChange,

            _ => throw new InvalidOperationException(
                "Unexpected replace role permissions result.")
        };
    }
}