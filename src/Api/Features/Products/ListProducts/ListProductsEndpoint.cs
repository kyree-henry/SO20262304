using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;

namespace SO20262304.Api.Features.Products.ListProducts;

public static class ListProductsEndpoint
{
  [Tags("Products")]
  [WolverineGet("/products")]
  public static Task<ListProductsResponse> Get(IMessageBus bus)
  {
    return bus.InvokeAsync<ListProductsResponse>(new ListProductsQuery());
  }
}
