using Wolverine;
using Wolverine.Http;
using SO20262304.Domain.Contracts;

namespace SO20262304.Api.Features.Products.GetStock;

[Tags("Products")]
public static class GetStockEndpoint
{
  [WolverineGet("/api/inventory/{productId}")]
  public static Task<ProductModel> Get(Guid productId, IMessageBus bus)
    => bus.InvokeAsync<ProductModel>(new GetStockQuery(productId));
}
