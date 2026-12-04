using InnovationHub.ServidorNet.Dtos;

namespace InnovationHub.ServidorNet.Servicios;

public interface IHealthService
{
    ServiceResult<HealthDto> GetStatus();
}
