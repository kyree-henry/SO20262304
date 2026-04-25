using FluentValidation;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using SO20262304.Application.Middleware;
using SO20262304.Infrastructure;
using Wolverine.Http;

namespace SO20262304.Api;

public class Startup(IConfiguration configuration)
{
  public IConfiguration Configuration { get; } = configuration;

  public void ConfigureServices(IServiceCollection services)
  {
    services.AddEndpointsApiExplorer();
    services.AddSwaggerGen(c =>
    {
      c.SwaggerDoc("v1", new() { Title = "Order Processing System", Version = "v1" });
    });

    services.AddOpenTelemetry()
      .ConfigureResource(r => r.AddService("InventoryApi"))
      .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddEntityFrameworkCoreInstrumentation()
        .AddSource("Wolverine")
        .AddConsoleExporter());

    services.AddInfrastructure(Configuration);
    services.AddWolverineHttp();
    services.AddHealthChecks()
      .AddNpgSql(Configuration.GetConnectionString("DefaultConnection")!,
        name: "postgresql",
        tags: ["db", "ready"]);

    services.AddExceptionHandler<GlobalExceptionHandler>();
    services.AddProblemDetails();
    services.AddValidatorsFromAssemblyContaining<Program>();
  }

  public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
  {
    app.UseSerilogRequestLogging();

    if (env.IsDevelopment())
    {
      app.UseSwagger();
      app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Inventory API v1"));
    }

    app.UseHttpsRedirection();
    app.UseExceptionHandler();
    
    app.UseRouting();
    
    app.UseEndpoints(endpoints =>
    {
      endpoints.MapHealthChecks("/health");
      endpoints.MapWolverineEndpoints();
    });
  }
}
