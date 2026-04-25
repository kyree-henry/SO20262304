using FluentValidation;
using FluentValidation.Results;
using DomainValidationException = SO20262304.Domain.Exceptions.ValidationException;

namespace SO20262304.Application.Middleware;

public class ValidationMiddleware
{
  public static Task Before(IEnumerable<IValidator> validators, object message)
  {
    ValidationContext<object> context = new (message);
    
    List<ValidationFailure> failures = validators
      .Select(v => v.Validate(context))
      .SelectMany(result => result.Errors)
      .Where(f => f != null)
      .ToList();

    if (failures.Any())
    {
      throw new DomainValidationException(failures);
    }

    return Task.CompletedTask;
  }
}
