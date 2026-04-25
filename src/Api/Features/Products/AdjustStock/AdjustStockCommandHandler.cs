using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Wolverine;
using Wolverine.Attributes;
using Wolverine.EntityFrameworkCore;
using SO20262304.Application.Events;
using SO20262304.Domain.Entities;
using SO20262304.Domain.Exceptions;
using SO20262304.Infrastructure.Persistence;

namespace SO20262304.Api.Features.Products.AdjustStock;

public record AdjustStockRequest(int NewQuantity, string Reason);
public record AdjustStockCommand(Guid ProductId, AdjustStockRequest Request);
public record AdjustStockResponse(Guid ProductId, int OldQuantity, int NewQuantity);

public class AdjustStockCommandValidator : AbstractValidator<AdjustStockCommand>
{
  public AdjustStockCommandValidator()
  {
    RuleFor(x => x.ProductId).NotEmpty();
    RuleFor(x => x.Request).NotNull();
    RuleFor(x => x.Request.NewQuantity).GreaterThanOrEqualTo(0);
    RuleFor(x => x.Request.Reason).NotEmpty().MaximumLength(500);
  }
}

public static class AdjustStockCommandHandler
{
  [Transactional]
  public static async Task<(AdjustStockResponse, OutgoingMessages)> Handle(
    AdjustStockCommand command,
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

    int oldQuantity = product.StockQuantity;
    product.StockQuantity = command.Request.NewQuantity;
    
    OutgoingMessages messages = new OutgoingMessages();
    messages.Add(new InventoryAdjustedEvent(
      product.Id,
      product.Sku,
      oldQuantity,
      product.StockQuantity,
      command.Request.Reason,
      DateTime.UtcNow));

    await db.SaveChangesAsync(ct);

    return (new AdjustStockResponse(product.Id, oldQuantity, product.StockQuantity), messages);
  }
}
