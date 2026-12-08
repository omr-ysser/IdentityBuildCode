namespace WorldMap.Application.Features.Permissions.Queries.GetAll;

public sealed class GetAllPermissionsQuery
{
    public string? Search { get; init; }
    public string Status { get; init; } = "active";
    public string SortBy { get; init; } = "key";
    public string SortDirection { get; init; } = "asc";
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}