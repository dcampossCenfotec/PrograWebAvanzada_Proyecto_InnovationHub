namespace InnovationHub.ServidorNet.Dtos;

public sealed record PaginationDto(long Page, int Size, long Total, long TotalPages);
