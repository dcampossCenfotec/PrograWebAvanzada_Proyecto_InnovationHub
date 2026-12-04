using System.Security.Cryptography;
using System.Text;

namespace InnovationHub.ServidorNet.Servicios;

public sealed class SessionTokenProtector
{
    private readonly byte[] key;
    public SessionTokenProtector(IConfiguration configuration)
    {
        try { key = Convert.FromBase64String(configuration["Token:Key"] ?? ""); }
        catch (FormatException) { throw new InvalidOperationException("Configura Token:Key en User Secrets con una clave base64 válida."); }
        if (key.Length < 32 || key.Length > 128)
            throw new InvalidOperationException("Token:Key debe codificar entre 32 y 128 bytes privados.");
    }

    public string Create() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
        .TrimEnd('=').Replace('+','-').Replace('/','_');

    public string Hash(string token) => Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(token)));
}
