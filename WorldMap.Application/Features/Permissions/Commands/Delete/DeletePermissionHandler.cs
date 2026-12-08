using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;

namespace WorldMap.Application.Features.Permissions.Delete;

public sealed class DeletePermissionHandler(IAppDbContext db)
{
    public async Task<DeletePermissionResponse> HandleAsync(
        DeletePermissionCommand command,
        CancellationToken cancellationToken)
    {
        var permission = await db.Permissions.SingleOrDefaultAsync(
            candidate => candidate.Id == command.PermissionId,
            cancellationToken);

        if (permission is null)
            return new DeletePermissionResponse(DeletePermissionStatus.NotFound);

        var isProtected = PermissionCatalog.All.Any(definition =>
            string.Equals(
                definition.Key,
                permission.Key,
                StringComparison.OrdinalIgnoreCase));

        if (isProtected)
            return new DeletePermissionResponse(DeletePermissionStatus.Protected);

        db.Permissions.Remove(permission);
        await db.SaveChangesAsync(cancellationToken);

        return new DeletePermissionResponse(DeletePermissionStatus.Deleted);
    }
}