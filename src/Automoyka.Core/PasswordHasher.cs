using System.Security.Cryptography;
using System.Text;

namespace Automoyka.Core;

/// <summary>
/// Хеширование и проверка паролей с использованием PBKDF2 (RFC 2898).
/// ТЗ 4.1.9: пароли хранятся в виде криптографических хешей.
/// </summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 10_000;

    /// <summary>Хеширует пароль и возвращает строку вида "base64hash.base64salt".</summary>
    public static string Hash(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password must not be null or empty.", nameof(password));

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        return Convert.ToHexString(hash) + "." + Convert.ToHexString(salt);
    }

    /// <summary>Проверяет пароль против хеша. Возвращает true, если пароль верен.</summary>
    public static bool Verify(string password, string hash)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;

        var parts = hash.Split('.');
        if (parts.Length != 2)
            return false;

        var storedHash = Convert.FromHexString(parts[0]);
        var salt = Convert.FromHexString(parts[1]);

        var computed = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        // Constant-time comparison
        return CryptographicOperations.FixedTimeEquals(storedHash, computed);
    }
}
