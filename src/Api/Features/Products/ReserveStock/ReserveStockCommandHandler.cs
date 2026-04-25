using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Wolverine;
using Wolverine.Attributes;
using Wolverine.EntityFrameworkCore;
using SO20262304.Application.Events;
using SO20262304.Domain.Entities;
using SO20262304.Domain.Exceptions;
using SO20262304.Infrastructure.Persistence;

namespace SO20262304.Api.Features.Products.ReserveStock;

public record ReserveStockRequest(int Quantity);
public record ReserveStockCommand(Guid ProductId, ReserveStockRequest Request);
public record ReserveStockResponse(Guid ProductId, int QuantityReserved, int RemainingStock);

public class ReserveStockCommandValidator : AbstractValidator<ReserveStockCommand>
{
  public ReserveStockCommandValidator()
  {
    RuleFor(x => x.ProductId).NotEmpty();
    RuleFor(x => x.Request).NotNull();
    RuleFor(x => x.Request.Quantity).GreaterThan(0);
  }
}

public static class ReserveStockCommandHandler
{
  [Transactional]
  public static async Task<(ReserveStockResponse, OutgoingMessages)> Handle(
    ReserveStockCommand command,
    ApplicationDbContext db,
    CancellationToken ct)
  {
    Product product = await db.Products
      .FromSqlInterpolated($@"
        SELECT * FROM ""dbo"".""Product""
        WHERE ""Id"" = {command.ProductId}
        FOR UPDATE")
      .FirstOrDefaultAsync(ct)
      ?? throw new ProductNotFoundException(command.ProductId);

    if (product.StockQuantity < command.Request.Quantity)
      throw new InsufficientStockException(product.Id, product.StockQuantity, command.Request.Quantity);

    product.StockQuantity -= command.Request.Quantity;
    
    OutgoingMessages messages = [];

    messages.Add(new InventoryReservedEvent(
      product.Id,
      product.Sku,
      command.Request.Quantity,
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

    await db.SaveChangesAsync(ct);

    return (new ReserveStockResponse(product.Id, command.Request.Quantity, product.StockQuantity), messages);
  }
}