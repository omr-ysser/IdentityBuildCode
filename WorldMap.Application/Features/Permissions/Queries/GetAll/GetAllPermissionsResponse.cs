namespace WorldMap.Application.Features.Permissions.Queries.GetAll;

public sealed record GetAllPermissionsResponse(
    IReadOnlyList<PermissionDetailsResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);