using Wolverine;
using Wolverine.Http;

namespace SO20262304.Api.Features.Products.ReplenishStock;

[Tags("Products")]
public static class ReplenishStockEndpoint
{
  [WolverinePost("/api/inventory/{productId}/replenish")]
  public static Task<ReplenishStockResponse> Post(Guid productId, ReplenishStockRequest request, IMessageBus bus)
    => bus.InvokeAsync<ReplenishStockResponse>(new ReplenishStockCommand(productId, request));
}
