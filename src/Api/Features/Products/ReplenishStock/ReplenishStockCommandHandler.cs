using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Wolverine;
using Wolverine.Attributes;
using Wolverine.EntityFrameworkCore;
using SO20262304.Application.Events;
using SO20262304.Domain.Entities;
using SO20262304.Domain.Exceptions;
using SO20262304.Infrastructure.Persistence;

namespace SO20262304.Api.Features.Products.ReplenishStock;

public record ReplenishStockRequest(int Quantity);
public record ReplenishStockCommand(Guid ProductId, ReplenishStockRequest Request);
public record ReplenishStockResponse(Guid ProductId, int NewStock);

public class ReplenishStockCommandValidator : AbstractValidator<ReplenishStockCommand>
{
  public ReplenishStockCommandValidator()
  {
    RuleFor(x => x.ProductId).NotEmpty();
    RuleFor(x => x.Request).NotNull();
    RuleFor(x => x.Request.Quantity).GreaterThan(0);
  }
}

public static class ReplenishStockCommandHandler
{
  [Transactional]
  public static async Task<(ReplenishStockResponse, OutgoingMessages)> Handle(
    ReplenishStockCommand command,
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

    product.StockQuantity += command.Request.Quantity;
    
    OutgoingMessages messages = new OutgoingMessages();
    messages.Add(new InventoryReplenishedEvent(
      product.Id,
      product.Sku,
      command.Request.Quantity,
      product.StockQuantity,
      DateTime.UtcNow));

    await db.SaveChangesAsync(ct);

    return (new ReplenishStockResponse(product.Id, product.StockQuantity), messages);
  }
}
