namespace SO20262304.Domain.Entities;

public class OrderItem : EntityBase<OrderItem>
{
  public override Guid Id { get; set; }
  public Guid OrderId { get; set; }
  public Guid ProductId { get; set; }
  public int Quantity { get; set; }
  public decimal UnitPrice { get; set; }
  public string ProductSku { get; set; } = string.Empty;
  public string ProductName { get; set; } = string.Empty;

  public Order Order { get; set; } = null!;
  public Product Product { get; set; } = null!;
}
