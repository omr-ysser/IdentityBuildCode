using System;
using System.Collections.Generic;
using System.Text;

using System.Security.Cryptography;
using WorldMap.Application.Abstractions.Security;

namespace WorldMap.Infrastructure.Security;

public sealed class PasswordHasher : IPasswordHasher
{
    private const int Iterations = 600_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Derive(password, salt);

        return $"v1.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string storedHash)
    {
        var parts = storedHash.Split('.');
        if (parts is not ["v1", _, _])
            return false;

        var salt = new byte[SaltSize];
        var expectedHash = new byte[HashSize];

        if (!Convert.TryFromBase64String(parts[1], salt, out var saltBytes)
            || saltBytes != SaltSize
            || !Convert.TryFromBase64String(parts[2], expectedHash, out var hashBytes)
            || hashBytes != HashSize)
        {
            return false;
        }

        var actualHash = Derive(password, salt);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static byte[] Derive(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(
            password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
}
