using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Crypto.Generators;

namespace InnovationHub.ServidorNet.Servicios;

// Formato y parámetros compartidos con servidor-js/src/security/password.js.
public sealed class ScryptPasswordHasher : IPasswordHasher
{
    private const string Prefix = "scrypt$N=16384$r=8$p=1$";

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var key = Derive(password, salt);
        try { return Prefix + Encode(salt) + "$" + Encode(key); }
        finally { CryptographicOperations.ZeroMemory(key); }
    }

    public bool Verify(string password, string? encoded)
    {
        // Validar antes del KDF: no aceptar parámetros arbitrarios ni entradas ilimitadas.
        if (encoded is null || encoded.Length > 512 || !encoded.StartsWith(Prefix, StringComparison.Ordinal))
            return false;
        var parts = encoded[Prefix.Length..].Split('$');
        if (parts.Length != 2 || !TryDecode(parts[0], out var salt)
            || !TryDecode(parts[1], out var expected) || salt.Length < 16 || expected.Length != 64)
            return false;
        var actual = Derive(password, salt);
        try { return CryptographicOperations.FixedTimeEquals(actual, expected); }
        finally { CryptographicOperations.ZeroMemory(actual); }
    }

    private static byte[] Derive(string password, byte[] salt)
    {
        var bytes = Encoding.UTF8.GetBytes(password);
        try { return SCrypt.Generate(bytes, salt, 16384, 8, 1, 64); }
        finally { CryptographicOperations.ZeroMemory(bytes); }
    }

    private static string Encode(byte[] bytes) => Convert.ToBase64String(bytes)
        .TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static bool TryDecode(string value, out byte[] bytes)
    {
        bytes = [];
        if (value.Length == 0 || value.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_')))
            return false;
        try
        {
            bytes = Convert.FromBase64String(value.Replace('-', '+').Replace('_', '/')
                .PadRight((value.Length + 3) / 4 * 4, '='));
            return Encode(bytes) == value;
        }
        catch (FormatException) { return false; }
    }
}
