namespace SO20262304.Domain.Exceptions;

public class BadRequestException : Exception
{
  public IDictionary<string, object?> Errors { get; } = new Dictionary<string, object?>();

  public BadRequestException(string message) : base(message) { }

  public BadRequestException(string message, IDictionary<string, object?> errors) : base(message)
  {
    Errors = errors;
  }
}
