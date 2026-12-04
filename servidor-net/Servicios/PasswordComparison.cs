using System.Security.Cryptography;

namespace InnovationHub.ServidorNet.Servicios;

// Una comparación scrypt también para correo desconocido o cuenta sin credencial.
public sealed class PasswordComparison(IPasswordHasher hasher)
{
    public string DummyHash { get; } = hasher.Hash(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
}
