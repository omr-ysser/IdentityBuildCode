using System;
using System.Threading;
using System.Threading.Tasks;
using WorldMap.Application.Features.RolePermissions;

namespace WorldMap.Application.Features.RolePermissions.Commands.AssignRolePermissions;

public sealed class AssignRolePermissionsHandler(RolePermissionWriter writer)
{
    public async Task<AssignRolePermissionsResult> HandleAsync(
        Guid actorAccountId,
        AssignRolePermissionsCommand command,
        CancellationToken cancellationToken)
    {
        var result = await writer.WriteAsync(
            actorAccountId,
            command.RoleId,
            command.PermissionIds,
            requireNoActivePermissions: true,
            cancellationToken: cancellationToken);

        return result switch
        {
            RolePermissionWriteResult.Success =>
                AssignRolePermissionsResult.Success,

            RolePermissionWriteResult.Forbidden =>
                AssignRolePermissionsResult.Forbidden,

            RolePermissionWriteResult.RoleNotFound =>
                AssignRolePermissionsResult.RoleNotFound,

            RolePermissionWriteResult.PermissionsNotFound =>
                AssignRolePermissionsResult.PermissionsNotFound,

            RolePermissionWriteResult.RoleAlreadyHasPermissions =>
                AssignRolePermissionsResult.RoleAlreadyHasPermissions,

            RolePermissionWriteResult.ConcurrentChange =>
                AssignRolePermissionsResult.ConcurrentChange,

            _ => throw new InvalidOperationException(
                $"Unexpected role permission write result: {result}.")
        };
    }
}