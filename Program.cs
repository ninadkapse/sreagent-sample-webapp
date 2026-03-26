using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;

var builder = WebApplication.CreateBuilder(args);

// Add Application Insights telemetry
builder.Services.AddApplicationInsightsTelemetry();

// Add health checks
builder.Services.AddHealthChecks()
    .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy("Application is running"))
    .AddCheck("memory", () =>
    {
        var allocatedMb = GC.GetTotalMemory(false) / 1024 / 1024;
        return allocatedMb < 500
            ? Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy($"Memory OK: {allocatedMb} MB")
            : Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Degraded($"Memory high: {allocatedMb} MB");
    });

builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Health check endpoints (used by App Service health check + SRE Agent monitoring)
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false // just checks if app responds
});

app.MapRazorPages();

// API endpoint for SRE Agent to query app info
app.MapGet("/api/info", () => new
{
    Application = "SRE Agent Sample Web App",
    Version = "1.0.0",
    Environment = app.Environment.EnvironmentName,
    Hostname = Environment.MachineName,
    Timestamp = DateTime.UtcNow,
    Runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription
});

// API endpoint to simulate load (for SRE Agent scaling tests)
app.MapGet("/api/stress/{seconds:int}", async (int seconds) =>
{
    var end = DateTime.UtcNow.AddSeconds(Math.Min(seconds, 30));
    while (DateTime.UtcNow < end) { /* busy loop */ }
    return Results.Ok(new { Message = $"Stressed for {Math.Min(seconds, 30)}s" });
});

app.Run();
