namespace InnovationHub.ServidorNet.Dtos;

public sealed record PagedResponse<T>(IReadOnlyList<T> Data, PaginationDto Pagination);
