using System;
using System.Collections.Generic;
using System.Text;

using System.Security.Cryptography;

namespace WorldMap.Application.Features.Auth.Sessions;

internal static class RefreshTokenGenerator
{
    internal const int Length = 64;

    internal static string Generate() =>
        Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    internal static string GetDigest(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
