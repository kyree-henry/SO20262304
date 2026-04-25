using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Wolverine;
using Wolverine.Attributes;
using Wolverine.EntityFrameworkCore;
using SO20262304.Application.Events;
using SO20262304.Domain.Contracts;
using SO20262304.Domain.Entities;
using SO20262304.Domain.Enums;
using SO20262304.Domain.Exceptions;
using SO20262304.Infrastructure.Persistence;

namespace SO20262304.Api.Features.Orders.PlaceOrder;

public record PlaceOrderRequest(List<OrderItemModel> Items);
public record PlaceOrderCommand(PlaceOrderRequest Request);
public record PlaceOrderResponse(Guid OrderId, string OrderNumber, string Status, int TotalItems);

public class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
{
  public PlaceOrderCommandValidator()
  {
    RuleFor(x => x.Request).NotNull();
    RuleFor(x => x.Request.Items).NotEmpty();
    RuleForEach(x => x.Request.Items).ChildRules(item => {
      item.RuleFor(i => i.ProductId).NotEmpty();
      item.RuleFor(i => i.Quantity).GreaterThan(0);
    });
  }
}

public static class PlaceOrderCommandHandler
{
  [Transactional]
  public static async Task<(PlaceOrderResponse, OutgoingMessages)> Handle(
    PlaceOrderCommand command,
    ApplicationDbContext db,
    CancellationToken ct)
  {
    List<Guid> productIds = command.Request.Items.Select(x => x.ProductId).Distinct().ToList();

    List<Product> products = await db.Products
      .FromSqlInterpolated($@"
        SELECT * FROM ""dbo"".""Product""
        WHERE ""Id"" = ANY({productIds})
        FOR UPDATE")
      .ToListAsync(ct);

    List<Guid> missingIds = productIds.Except(products.Select(p => p.Id)).ToList();
    if (missingIds.Any())
    {
      throw new ProductsNotFoundException(missingIds);
    }

    List<object> insufficientStock = [];
    foreach (OrderItemModel item in command.Request.Items)
    {
      Product product = products.First(p => p.Id == item.ProductId);
      if (product.StockQuantity < item.Quantity)
      {
        insufficientStock.Add(new { item.ProductId, product.StockQuantity, RequestedQuantity = item.Quantity });
      }
    }

    if (insufficientStock.Any())
    {
      throw new MultipleInsufficientStockException(insufficientStock);
    }

    Order order = new ()
    {
      OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()[..4]}",
      Status = OrderStatus.Confirmed
    };

    OutgoingMessages messages = new OutgoingMessages();
    decimal totalOrderPrice = 0;

    foreach (OrderItemModel item in command.Request.Items)
    {
      Product product = products.First(p => p.Id == item.ProductId);
      
      product.StockQuantity -= item.Quantity;
      totalOrderPrice += product.Price * item.Quantity;

      order.Items.Add(new OrderItem
      {
        ProductId = product.Id,
        Quantity = item.Quantity,
        UnitPrice = product.Price,
        ProductSku = product.Sku,
        ProductName = product.Name
      });
      

      messages.Add(new InventoryReservedEvent(
        product.Id,
        product.Sku,
        item.Quantity,
        product.StockQuantity,
        DateTime.UtcNow));

      if (product.StockQuantity <= product.ReorderLevel)
      {
        messages.Add(new LowStockDetectedEvent(
          product.Id,
          product.Sku,
          product.StockQuantity,
          product.ReorderLevel,
          DateTime.UtcNow));
      }
    }

    order.TotalPrice = totalOrderPrice;
    db.Orders.Add(order);
    
    messages.Add(new OrderPlacedEvent(
      order.Id,
      order.OrderNumber,
      order.Items.Count,
      DateTime.UtcNow));

    await db.SaveChangesAsync(ct);

    return (new PlaceOrderResponse(order.Id, order.OrderNumber, order.Status.ToString(), order.Items.Count), messages);
  }
}