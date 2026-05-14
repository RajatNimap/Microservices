namespace ProductService.Models;

public sealed record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

