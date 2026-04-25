using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Elastic.Serilog.Sinks;
using Elastic.Ingest.Elasticsearch;
using Elastic.Ingest.Elasticsearch.DataStreams;

namespace SO20262304.Application;

public static class Logging
{
  public static Action<HostBuilderContext, LoggerConfiguration> ConfigureLogger =>
    (context, loggerConfiguration) =>
    {
      var env = context.HostingEnvironment;
      loggerConfiguration
        .MinimumLevel.Information()
        .Enrich.FromLogContext()
        .Enrich.WithProperty("ApplicationName", env.ApplicationName)
        .Enrich.WithProperty("EnvironmentName", env.EnvironmentName)
        .Enrich.WithExceptionDetails()
        .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
        .WriteTo.Console();

      if (env.IsDevelopment())
        loggerConfiguration.MinimumLevel.Override("Catalog", LogEventLevel.Debug);

      var elasticUrl = context.Configuration.GetValue<string>("ElasticConfiguration:Uri");
      if (!string.IsNullOrEmpty(elasticUrl) && Uri.TryCreate(elasticUrl, UriKind.Absolute, out var elasticUri))
      {
        loggerConfiguration.WriteTo.Elasticsearch(
          [elasticUri],
          cfg =>
          {
            cfg.BootstrapMethod = BootstrapMethod.Failure;
            cfg.DataStream = new DataStreamName("logs", "generic");
          });
      }
    };
}
