using Microsoft.EntityFrameworkCore;
using SO20262304.Application.Mapping;
using SO20262304.Domain.Contracts;
using SO20262304.Domain.Entities;
using SO20262304.Domain.Exceptions;
using SO20262304.Infrastructure.Persistence;

namespace SO20262304.Api.Features.Products.GetStock;

public record GetStockQuery(Guid ProductId);

public static class GetStockQueryHandler
{
  public static async Task<ProductModel> Handle(
    GetStockQuery query,
    ApplicationDbContext db,
    CancellationToken ct)
  {
    Product product = await db.Products
      .AsNoTracking()
      .FirstOrDefaultAsync(x => x.Id == query.ProductId, ct)
      ?? throw new ProductNotFoundException(query.ProductId);

    return product.ToModel();
  }
}
