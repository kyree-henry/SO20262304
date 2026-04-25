using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SO20262304.Infrastructure.Persistence;
using SO20262304.Infrastructure.Interceptors;
using SO20262304.Infrastructure.Services;
using SO20262304.Application.Services;

namespace SO20262304.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddScoped<AuditableEntityInterceptor>();

    services.AddDbContext<ApplicationDbContext>((sp, options) =>
    {
      AuditableEntityInterceptor interceptor = sp.GetRequiredService<AuditableEntityInterceptor>();
      
      options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
          .AddInterceptors(interceptor);
    });

    services.AddScoped<IPaymentService, PaymentService>();
    services.AddScoped<IEmailService, EmailService>();
    services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();

    return services;
  }
}