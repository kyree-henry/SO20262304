using Microsoft.EntityFrameworkCore;
using SO20262304.Application.Mapping;
using SO20262304.Domain.Contracts;
using SO20262304.Infrastructure.Persistence;

namespace SO20262304.Api.Features.Orders.ListOrders;

public record ListOrdersQuery();
public record ListOrdersResponse(List<OrderModel> Orders);

public static class ListOrdersQueryHandler
{
  public static async Task<ListOrdersResponse> Handle(
    ListOrdersQuery query,
    ApplicationDbContext db,
    CancellationToken ct)
  {
    List<OrderModel> orders = await db.Orders
      .AsNoTracking()
      .Include(x => x.Items)
      .OrderByDescending(x => x.CreatedAt)
      .Select(x => x.ToModel())
      .ToListAsync(ct);

    return new ListOrdersResponse(orders);
  }
}