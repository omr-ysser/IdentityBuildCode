using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Auth.ChangeEmail.Managed;

public sealed record ChangeManagedEmailCommand(string NewEmail);

public enum ChangeManagedEmailResult
{
    Changed,
    Forbidden,
    AccountNotFound,
    SameEmail,
    EmailAlreadyExists
}
