namespace SO20262304.Domain.Contracts;

public record CreateProductModel(
  string Sku,
  string Name,
  int StockQuantity,
  int ReorderLevel,
  decimal Price);

public record UpdateProductModel(
  string? Name,
  int? ReorderLevel,
  decimal? Price);

public record ProductModel(
  Guid Id,
  string Sku,
  string Name,
  int StockQuantity,
  int ReorderLevel,
  decimal Price,
  DateTime CreatedAt,
  DateTime? UpdatedAt);
