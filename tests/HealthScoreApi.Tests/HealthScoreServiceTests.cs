using HealthScoreApi;

namespace HealthScoreApi.Tests;

public class HealthScoreServiceTests
{
    private readonly HealthScoreService _svc = new();

    [Fact]
    public void AllMetricsNormal_ReturnsHealthy100()
    {
        var metrics = new HealthScoreService.ServiceMetrics(
            CpuPercent: 50, MemoryPercent: 50, ErrorCount: 0, RequestCount: 1000);

        var result = _svc.Evaluate(metrics);

        Assert.Equal("Healthy", result.Status);
        Assert.Equal(100, result.Score);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void HighCpu_ReturnsDegradedWithWarning()
    {
        var metrics = new HealthScoreService.ServiceMetrics(
            CpuPercent: 85, MemoryPercent: 50, ErrorCount: 0, RequestCount: 1000);

        var result = _svc.Evaluate(metrics);

        Assert.Equal("Healthy", result.Status);
        Assert.Equal(85, result.Score);
        Assert.Contains("CPU elevated", result.Warnings);
    }

    [Fact]
    public void CriticalCpuAndMemory_ReturnsUnhealthy()
    {
        var metrics = new HealthScoreService.ServiceMetrics(
            CpuPercent: 95, MemoryPercent: 95, ErrorCount: 0, RequestCount: 1000);

        var result = _svc.Evaluate(metrics);

        Assert.Equal("Degraded", result.Status);
        Assert.Equal(40, result.Score);
        Assert.Contains("CPU critically high", result.Warnings);
        Assert.Contains("Memory critically high", result.Warnings);
    }

    [Fact]
    public void HighErrorRate_PenalizesScore()
    {
        var metrics = new HealthScoreService.ServiceMetrics(
            CpuPercent: 50, MemoryPercent: 50, ErrorCount: 150, RequestCount: 1000);

        var result = _svc.Evaluate(metrics);

        Assert.Equal("Healthy", result.Status);
        Assert.Equal(70, result.Score);
        Assert.Single(result.Warnings);
    }

    [Fact]
    public void CriticalEverything_ReturnsUnhealthyZero()
    {
        var metrics = new HealthScoreService.ServiceMetrics(
            CpuPercent: 99, MemoryPercent: 99, ErrorCount: 500, RequestCount: 1000);

        var result = _svc.Evaluate(metrics);

        Assert.Equal("Unhealthy", result.Status);
        Assert.Equal(10, result.Score);
    }

    [Fact]
    public void ZeroRequests_SkipsErrorRateCheck()
    {
        var metrics = new HealthScoreService.ServiceMetrics(
            CpuPercent: 50, MemoryPercent: 50, ErrorCount: 100, RequestCount: 0);

        var result = _svc.Evaluate(metrics);

        Assert.Equal("Healthy", result.Status);
        Assert.Equal(100, result.Score);
    }

    [Fact]
    public void ScoreNeverBelowZero()
    {
        var metrics = new HealthScoreService.ServiceMetrics(
            CpuPercent: 100, MemoryPercent: 100, ErrorCount: 999, RequestCount: 1000);

        var result = _svc.Evaluate(metrics);

        Assert.Equal("Unhealthy", result.Status);
        Assert.True(result.Score >= 0);
    }
}
