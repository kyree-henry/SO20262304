namespace SO20262304.Domain.Exceptions;

public class ProductNotFoundException : NotFoundException
{
  public Guid ProductId { get; }

  public ProductNotFoundException(Guid productId)
    : base($"Product with ID {productId} was not found.")
  {
    ProductId = productId;
    Errors.Add("ProductId", productId);
  }
}
