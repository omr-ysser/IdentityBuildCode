namespace WorldMap.Application.Features.RolePermissions.Queries.GetRolesByPermission;

public sealed class GetRolesByPermissionRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}