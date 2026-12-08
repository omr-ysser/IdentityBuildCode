using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;

namespace WorldMap.Application.Features.Permissions.Queries.GetById;

public sealed class GetPermissionByIdHandler(IAppDbContext db)
{
    public Task<PermissionDetailsResponse?> HandleAsync(
        GetPermissionByIdQuery query,
        CancellationToken cancellationToken)
    {
        var permissions = db.Permissions.AsNoTracking();

        if (query.IncludeDeleted)
            permissions = permissions.IgnoreQueryFilters();

        return permissions
            .Where(permission => permission.Id == query.PermissionId)
            .Select(permission => new PermissionDetailsResponse(
                permission.Id,
                permission.Key,
                permission.Name,
                permission.DeletedAtUtc,
                permission.DeletedByAccountId))
            .SingleOrDefaultAsync(cancellationToken);
    }
}