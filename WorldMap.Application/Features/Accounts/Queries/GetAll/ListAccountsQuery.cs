using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;

namespace WorldMap.Application.Features.Accounts.Queries.GetAll;

public sealed class ListAccountsQuery
{
    [StringLength(254)]
    public string? Search { get; set; }

    public bool? Enabled { get; set; }

    public bool? Verified { get; set; }

    [StringLength(80)]
    public string? RoleKey { get; set; }

    [EnumDataType(typeof(AccountSortBy))]
    public AccountSortBy SortBy { get; set; } = AccountSortBy.CreatedAt;

    [EnumDataType(typeof(AccountSortDirection))]
    public AccountSortDirection SortDirection { get; set; } =
        AccountSortDirection.Desc;

    [EnumDataType(typeof(AccountInclude))]
    public AccountInclude Include { get; set; } = AccountInclude.None;

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
