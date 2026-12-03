# SURIMI Common

The SURIMI Common library provides utility functions and services for gRPC applications, including exception handling, validation, and version metadata management.

## OpenTelemetry

Call the extension once during startup in any `IHostApplicationBuilder` application (including ASP.NET Core services):

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.ConfigureOpenTelemetry();
```

Optionally supply a fallback name, e.g. `builder.ConfigureOpenTelemetry("controller")`. `OTEL_SERVICE_NAME` takes precedence; otherwise the supplied name or application name is used. This configures structured logging (formatted messages, properties, and scopes), ASP.NET Core and HTTP client tracing with exception recording, and gRPC client tracing. It does not configure metrics.

Logs and traces are exported when `OTEL_EXPORTER_OTLP_ENDPOINT` is configured, as supplied by Aspire. Standard OTLP exporter environment settings, including protocol and authentication headers, are honored. Without an endpoint, collection is configured but no OTLP exporter is added. Do not clear logging providers afterwards. `AddServiceDefaults()` remains separate and does not implicitly configure telemetry.