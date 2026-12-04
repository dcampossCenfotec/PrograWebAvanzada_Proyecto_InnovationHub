namespace InnovationHub.ServidorNet.Infraestructura;

public sealed record ClientOrigin(string Value)
{
    public static ClientOrigin FromConfiguration(IConfiguration configuration)
    {
        var value = configuration["Client:Origin"]?.Trim();
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || uri.Scheme is not ("http" or "https")
            || uri.AbsolutePath != "/" || uri.Query.Length != 0
            || uri.Fragment.Length != 0 || uri.UserInfo.Length != 0)
            throw new InvalidOperationException("Client:Origin debe ser un origen HTTP(S) explícito.");
        return new ClientOrigin(uri.GetLeftPart(UriPartial.Authority));
    }
}
