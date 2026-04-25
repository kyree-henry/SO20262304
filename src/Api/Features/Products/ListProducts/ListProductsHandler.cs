using Microsoft.EntityFrameworkCore;
using SO20262304.Application.Mapping;
using SO20262304.Domain.Contracts;
using SO20262304.Infrastructure.Persistence;

namespace SO20262304.Api.Features.Products.ListProducts;

public record ListProductsQuery();
public record ListProductsResponse(List<ProductModel> Products);

public static class ListProductsHandler
{
  public static async Task<ListProductsResponse> Handle(
    ListProductsQuery query,
    ApplicationDbContext db,
    CancellationToken ct)
  {
    List<ProductModel> products = await db.Products
      .AsNoTracking()
      .OrderBy(x => x.Name)
      .Select(x => x.ToModel())
      .ToListAsync(ct);

    return new ListProductsResponse(products);
  }
}
