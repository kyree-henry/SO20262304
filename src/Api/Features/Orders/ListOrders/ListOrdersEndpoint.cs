using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;

namespace SO20262304.Api.Features.Orders.ListOrders;

public static class ListOrdersEndpoint
{
  [Tags("Orders")]
  [WolverineGet("/orders")]
  public static Task<ListOrdersResponse> Get(IMessageBus bus)
  {
    return bus.InvokeAsync<ListOrdersResponse>(new ListOrdersQuery());
  }
}