using Wolverine;
using Wolverine.Http;

namespace SO20262304.Api.Features.Products.AdjustStock;

[Tags("Products")]
public static class AdjustStockEndpoint
{
  [WolverinePut("/api/inventory/{productId}/adjust")]
  public static Task<AdjustStockResponse> Put(Guid productId, AdjustStockRequest request, IMessageBus bus)
    => bus.InvokeAsync<AdjustStockResponse>(new AdjustStockCommand(productId, request));
}