namespace SO20262304.Domain.Exceptions;

public class InsufficientStockException : BadRequestException
{
  public Guid ProductId { get; }
  public int AvailableQuantity { get; }
  public int RequestedQuantity { get; }

  public InsufficientStockException(Guid productId, int availableQuantity, int requestedQuantity)
    : base($"Insufficient stock for product {productId}. Available: {availableQuantity}, Requested: {requestedQuantity}")
  {
    ProductId = productId;
    AvailableQuantity = availableQuantity;
    RequestedQuantity = requestedQuantity;
    
    Errors.Add("ProductId", productId);
    Errors.Add("AvailableQuantity", availableQuantity);
    Errors.Add("RequestedQuantity", requestedQuantity);
  }
}
