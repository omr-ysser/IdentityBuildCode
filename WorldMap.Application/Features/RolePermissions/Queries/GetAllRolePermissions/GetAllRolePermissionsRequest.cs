using System;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetAllRolePermissions;

public sealed class GetAllRolePermissionsRequest
{
    public string? Search { get; set; }
    public string? RoleSearch { get; set; }
    public string? PermissionSearch { get; set; }
    public Guid? PermissionId { get; set; }

    public DateTimeOffset? CreatedFromUtc { get; set; }
    public DateTimeOffset? CreatedToUtc { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    public string SortBy { get; set; } = "roleName";
    public string SortDirection { get; set; } = "asc";
}