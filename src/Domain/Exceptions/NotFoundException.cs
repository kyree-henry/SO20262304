namespace SO20262304.Domain.Exceptions;

public class NotFoundException : Exception
{
  public IDictionary<string, object?> Errors { get; } = new Dictionary<string, object?>();

  public NotFoundException(string message) : base(message) { }

  public NotFoundException(string message, IDictionary<string, object?> errors) : base(message)
  {
    Errors = errors;
  }
}
