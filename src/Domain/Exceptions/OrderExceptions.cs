namespace SO20262304.Domain.Exceptions;

public class ProductsNotFoundException : NotFoundException
{
  public IEnumerable<Guid> MissingIds { get; }

  public ProductsNotFoundException(IEnumerable<Guid> missingIds)
    : base("One or more products were not found.")
  {
    MissingIds = missingIds;
    Errors.Add("MissingProductIds", missingIds);
  }
}

public class MultipleInsufficientStockException : BadRequestException
{
  public IEnumerable<object> Failures { get; }

  public MultipleInsufficientStockException(IEnumerable<object> failures)
    : base("One or more products have insufficient stock.")
  {
    Failures = failures;
    Errors.Add("InsufficientStock", failures);
  }
}

public class OrderNotFoundException : NotFoundException
{
  public Guid OrderId { get; }

  public OrderNotFoundException(Guid orderId)
    : base($"Order with ID {orderId} was not found.")
  {
    OrderId = orderId;
    Errors.Add("OrderId", orderId);
  }
}
