using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Accounts.Commands.ChangeAccountStatus;

public enum ChangeAccountStatusResult
{
    Saved,
    InvalidRequest,
    Forbidden,
    NotFound,
    Conflict
}

public sealed record ChangeAccountStatusResponse(
    ChangeAccountStatusResult Status);
