using Serilog;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using SO20262304.Application.Middleware;
using SO20262304.Infrastructure;
using SO20262304.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using SO20262304.Application;
using SO20262304.Application.Services;

namespace SO20262304.Api;

public class Program
{
  public async static Task Main(string[] args)
  {
    Log.Logger = new LoggerConfiguration()
      .WriteTo.Console()
      .CreateBootstrapLogger();

    try
    {
      Log.Information("Starting web host");
      IHost host = CreateHostBuilder(args).Build();

      using (IServiceScope scope = host.Services.CreateScope())
      {
        IServiceProvider serviceProvider = scope.ServiceProvider;
        ApplicationDbContext db = serviceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        IDatabaseSeeder seeder = serviceProvider.GetRequiredService<IDatabaseSeeder>();
        await seeder.Initialize();
      }

      await host.RunAsync();
    }
    catch (Exception ex)
    {
      Log.Fatal(ex, "Host terminated unexpectedly");
    }
    finally
    {
      Log.CloseAndFlush();
    }
  }

  public static IHostBuilder CreateHostBuilder(string[] args) =>
    Host.CreateDefaultBuilder(args)
      .UseSerilog(Logging.ConfigureLogger)
      .ConfigureWebHostDefaults(webBuilder =>
      {
        webBuilder.UseStaticWebAssets();
        webBuilder.UseStartup<Startup>();
      })
      .UseWolverine(opts =>
      {
        opts.Discovery.IncludeAssembly(typeof(DependencyInjection).Assembly);
        opts.Discovery.IncludeAssembly(typeof(Program).Assembly);
        
        // In-memory dispatch
        
        opts.Policies.Add<ValidationPolicy>();
      });
}