 namespace Application.DTOs;

public record CreateServiceDto(
    string Name,
    decimal Price,
    string? Description
);