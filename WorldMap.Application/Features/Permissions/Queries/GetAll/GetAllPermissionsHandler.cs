using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;

namespace WorldMap.Application.Features.Permissions.Queries.GetAll;

public sealed class GetAllPermissionsHandler(IAppDbContext db)
{
    public async Task<GetAllPermissionsResponse> HandleAsync(
        GetAllPermissionsQuery query,
        CancellationToken cancellationToken)
    {
        var permissions = db.Permissions.AsNoTracking();

        if (query.Status is "deleted" or "all")
            permissions = permissions.IgnoreQueryFilters();

        if (query.Status is "deleted")
        {
            permissions = permissions.Where(
                permission => permission.DeletedAtUtc != null);
        }

        var search = query.Search?.Trim();

        if (!string.IsNullOrEmpty(search))
        {
            var normalizedSearch = search.ToUpperInvariant();

            permissions = permissions.Where(permission =>
                permission.Key.ToUpper().Contains(normalizedSearch) ||
                permission.NormalizedName.Contains(normalizedSearch));
        }

        var totalCount = await permissions.CountAsync(cancellationToken);

        var sortedPermissions = (query.SortBy, query.SortDirection) switch
        {
            ("name", "asc") => permissions.OrderBy(
                permission => permission.NormalizedName),

            ("name", "desc") => permissions.OrderByDescending(
                permission => permission.NormalizedName),

            ("key", "desc") => permissions.OrderByDescending(
                permission => permission.Key),

            _ => permissions.OrderBy(permission => permission.Key)
        };

        var offset = checked((query.Page - 1) * query.PageSize);

        var items = await sortedPermissions
            .ThenBy(permission => permission.Id)
            .Skip(offset)
            .Take(query.PageSize)
            .Select(permission => new PermissionDetailsResponse(
                permission.Id,
                permission.Key,
                permission.Name,
                permission.DeletedAtUtc,
                permission.DeletedByAccountId))
            .ToListAsync(cancellationToken);

        return new GetAllPermissionsResponse(
            items,
            query.Page,
            query.PageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)query.PageSize));
    }
}