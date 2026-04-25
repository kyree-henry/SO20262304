namespace SO20262304.Domain.Entities;

public class Product : EntityBase<Product>
{
  public override Guid Id { get; set; }
  public string Sku { get; set; } = string.Empty;
  public string Name { get; set; } = string.Empty;
  public int StockQuantity { get; set; }
  public int ReorderLevel { get; set; }
  public decimal Price { get; set; }
}