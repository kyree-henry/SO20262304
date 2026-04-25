using SO20262304.Domain.Enums;

namespace SO20262304.Domain.Entities;

public class Order : EntityBase<Order>
{
  public override Guid Id { get; set; }
  public string OrderNumber { get; set; } = string.Empty;
  public OrderStatus Status { get; set; }
  public decimal TotalPrice { get; set; }
  public List<OrderItem> Items { get; set; } = [];
}
