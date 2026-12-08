using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Auth.Register.Public;

public sealed record RegisterCommand(string Email, string Password);
