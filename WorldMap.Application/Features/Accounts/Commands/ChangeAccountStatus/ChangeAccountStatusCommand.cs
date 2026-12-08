using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Accounts.Commands.ChangeAccountStatus;

public sealed record ChangeAccountStatusCommand(
    Guid AccountId,
    bool? IsActive);