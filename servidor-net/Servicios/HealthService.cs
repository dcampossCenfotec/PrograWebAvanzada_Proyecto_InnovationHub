using InnovationHub.ServidorNet.Dtos;

namespace InnovationHub.ServidorNet.Servicios;

// Comprueba vida del proceso; no afirma disponibilidad de SQL Server.
public sealed class HealthService : IHealthService
{
    public ServiceResult<HealthDto> GetStatus() =>
        ServiceResult<HealthDto>.Success(new HealthDto("ok", "innovation-hub-api"));
}
