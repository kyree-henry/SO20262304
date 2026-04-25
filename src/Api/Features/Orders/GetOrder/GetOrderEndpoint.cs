using Wolverine;
using Wolverine.Http;
using SO20262304.Domain.Contracts;

namespace SO20262304.Api.Features.Orders.GetOrder;

[Tags("Orders")]
public static class GetOrderEndpoint
{
  [WolverineGet("/api/orders/{orderId}")]
  public static Task<OrderModel> Get(Guid orderId, IMessageBus bus)
    => bus.InvokeAsync<OrderModel>(new GetOrderQuery(orderId));
}