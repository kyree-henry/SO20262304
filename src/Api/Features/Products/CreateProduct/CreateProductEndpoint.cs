using Wolverine;
using Wolverine.Http;
using SO20262304.Domain.Contracts;

namespace SO20262304.Api.Features.Products.CreateProduct;

[Tags("Products")]
public static class CreateProductEndpoint
{
  [WolverinePost("/products")]
  public static Task<ProductModel> Post(CreateProductRequest request, IMessageBus bus)
    => bus.InvokeAsync<ProductModel>(new CreateProductCommand(request));
}