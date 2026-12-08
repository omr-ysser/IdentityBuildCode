using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Auth.ChangeEmail;

public sealed record RequestEmailChangeResult(
    ChangeEmailResult Status,
    string? ConfirmationToken = null);
