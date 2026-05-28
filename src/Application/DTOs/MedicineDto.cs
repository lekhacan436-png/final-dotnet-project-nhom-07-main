namespace Application.DTOs;

public record MedicineDto(
    string Name,
    string Unit,
    decimal UnitPrice,
    int StockQuantity,
    string? Description
);