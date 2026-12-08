using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Accounts.Commands.UpdateAccount;

public sealed record UpdateAccountCommand(
    Guid AccountId,
    string FullName);
