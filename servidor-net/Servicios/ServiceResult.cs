namespace InnovationHub.ServidorNet.Servicios;

// El servicio informa el resultado; el controlador elige la respuesta HTTP.
public sealed record ServiceResult<T>
{
    private ServiceResult(T? value, ServiceError? error) => (Value, Error) = (value, error);

    public T? Value { get; }
    public ServiceError? Error { get; }
    public bool IsSuccess => Error is null;

    public static ServiceResult<T> Success(T value) => new(value, null);
    public static ServiceResult<T> Failure(ServiceError error) =>
        new(default, error ?? throw new ArgumentNullException(nameof(error)));
}
