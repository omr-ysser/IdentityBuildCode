using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Accounts.Queries.GetAll;

public sealed record ListAccountsResponse(
    IReadOnlyList<AccountResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);
