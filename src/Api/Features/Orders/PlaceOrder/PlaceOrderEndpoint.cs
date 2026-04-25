using Wolverine;
using Wolverine.Http;

namespace SO20262304.Api.Features.Orders.PlaceOrder;

[Tags("Orders")]
public static class PlaceOrderEndpoint
{
  [WolverinePost("/orders")]
  public static Task<PlaceOrderResponse> Post(PlaceOrderRequest request, IMessageBus bus)
    => bus.InvokeAsync<PlaceOrderResponse>(new PlaceOrderCommand(request));
}