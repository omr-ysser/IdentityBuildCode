using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Auth.ChangePassword;

public sealed record ChangePasswordCommand(
    string CurrentPassword,
    string NewPassword);
