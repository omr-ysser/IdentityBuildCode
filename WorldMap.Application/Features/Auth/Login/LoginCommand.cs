using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Auth.Login;

public sealed record LoginCommand(string Email, string Password);
