using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Accounts.Queries.GetById;

public sealed record GetAccountByIdQuery(
    Guid AccountId,
    AccountInclude Include);
