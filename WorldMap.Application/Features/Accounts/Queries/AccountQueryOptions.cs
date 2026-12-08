using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Accounts.Queries;

public enum AccountInclude
{
    None,
    Roles,
    RolesAndPermissions
}

public enum AccountSortBy
{
    CreatedAt,
    Email
}

public enum AccountSortDirection
{
    Asc,
    Desc
}
