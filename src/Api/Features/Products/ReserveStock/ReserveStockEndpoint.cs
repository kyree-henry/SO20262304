using Wolverine;
using Wolverine.Http;

namespace SO20262304.Api.Features.Products.ReserveStock;

[Tags("Products")]
public static class ReserveStockEndpoint
{
  [WolverinePost("/api/inventory/{productId}/reserve")]
  public static Task<ReserveStockResponse> Post(Guid productId, ReserveStockRequest request, IMessageBus bus)
    => bus.InvokeAsync<ReserveStockResponse>(new ReserveStockCommand(productId, request));
}