namespace InnovationHub.ServidorNet.Servicios;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string? encoded);
}
