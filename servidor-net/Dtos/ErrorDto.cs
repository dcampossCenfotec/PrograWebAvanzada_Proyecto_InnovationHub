namespace InnovationHub.ServidorNet.Dtos;

public sealed record ErrorDto(string Code, string Message, IReadOnlyDictionary<string, string> Fields);
