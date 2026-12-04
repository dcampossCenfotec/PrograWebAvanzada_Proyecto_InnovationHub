namespace InnovationHub.ServidorNet.Servicios;

public sealed record SessionActor(Guid UserId, Guid SessionId);

// Vive solo durante una petición; jamás es un singleton ni serializa entidades.
public sealed class CurrentActor
{
    public SessionActor? Value { get; internal set; }
    public SessionActor Require() => Value ?? throw new InvalidOperationException("Falta el filtro de sesión requerido.");
}
