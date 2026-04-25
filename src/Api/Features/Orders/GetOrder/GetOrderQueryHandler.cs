using Microsoft.EntityFrameworkCore;
using SO20262304.Application.Mapping;
using SO20262304.Domain.Contracts;
using SO20262304.Domain.Entities;
using SO20262304.Domain.Exceptions;
using SO20262304.Infrastructure.Persistence;

namespace SO20262304.Api.Features.Orders.GetOrder;

public record GetOrderQuery(Guid OrderId);

public static class GetOrderQueryHandler
{
  public static async Task<OrderModel> Handle(
    GetOrderQuery query,
    ApplicationDbContext db,
    CancellationToken ct)
  {
    Order order = await db.Orders
      .Include(x => x.Items)
      .FirstOrDefaultAsync(x => x.Id == query.OrderId, ct)
      ?? throw new OrderNotFoundException(query.OrderId);

    return order.ToModel();
  }
}