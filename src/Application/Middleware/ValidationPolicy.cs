using Wolverine;
using Wolverine.Configuration;
using Wolverine.Runtime.Handlers;
using JasperFx.CodeGeneration;
using JasperFx.CodeGeneration.Model;
using JasperFx.CodeGeneration.Frames;
using Lamar;

namespace SO20262304.Application.Middleware;

public class ValidationPolicy : IWolverinePolicy
{
  public void Apply(IReadOnlyList<HandlerChain> chains, GenerationRules rules, IContainer container)
  {
    foreach (var chain in chains)
    {
      chain.Middleware.Add(new MethodCall(typeof(ValidationMiddleware), nameof(ValidationMiddleware.Before)));
    }
  }
}
