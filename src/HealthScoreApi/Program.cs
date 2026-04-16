using HealthScoreApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<HealthScoreService>();

var app = builder.Build();

app.MapGet("/health", (HealthScoreService svc) =>
{
    // Demo: return a healthy score with sample metrics
    var metrics = new HealthScoreService.ServiceMetrics(
        CpuPercent: 45, MemoryPercent: 60, ErrorCount: 2, RequestCount: 1000);
    return svc.Evaluate(metrics);
});

app.MapPost("/health/evaluate", (HealthScoreService.ServiceMetrics metrics, HealthScoreService svc) =>
{
    return svc.Evaluate(metrics);
});

app.Run();

// Make Program accessible for integration tests
public partial class Program { }
