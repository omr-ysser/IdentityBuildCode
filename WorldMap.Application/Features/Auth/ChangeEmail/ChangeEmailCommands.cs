using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Auth.ChangeEmail;

public sealed record RequestEmailChangeCommand(
    string NewEmail,
    string CurrentPassword);

public sealed record ConfirmEmailChangeCommand(string Token);

public enum ChangeEmailResult
{
    Success,
    InvalidCredentials,
    Forbidden,
    SameEmail,
    EmailAlreadyExists,
    InvalidToken
}
