namespace HealthScoreApi;

/// <summary>
/// Computes a health score for a service based on its metrics.
/// </summary>
public class HealthScoreService
{
    public record ServiceMetrics(double CpuPercent, double MemoryPercent, int ErrorCount, int RequestCount);

    public record HealthResult(string Status, double Score, string[] Warnings);

    /// <summary>
    /// Returns a health score (0-100) and status (Healthy/Degraded/Unhealthy) based on metrics.
    /// </summary>
    public HealthResult Evaluate(ServiceMetrics metrics)
    {
        var warnings = new List<string>();
        var score = 100.0;

        // CPU penalty
        if (metrics.CpuPercent > 90)
        {
            score -= 30;
            warnings.Add("CPU critically high");
        }
        else if (metrics.CpuPercent > 70)
        {
            score -= 15;
            warnings.Add("CPU elevated");
        }

        // Memory penalty
        if (metrics.MemoryPercent > 90)
        {
            score -= 30;
            warnings.Add("Memory critically high");
        }
        else if (metrics.MemoryPercent > 70)
        {
            score -= 15;
            warnings.Add("Memory elevated");
        }

        // Error rate penalty
        if (metrics.RequestCount > 0)
        {
            var errorRate = (double)metrics.ErrorCount / metrics.RequestCount;
            if (errorRate > 0.1)
            {
                score -= 30;
                warnings.Add($"Error rate {errorRate:P1} exceeds 10%");
            }
            else if (errorRate > 0.01)
            {
                score -= 10;
                warnings.Add($"Error rate {errorRate:P1} exceeds 1%");
            }
        }

        score = Math.Max(0, score);

        var status = score switch
        {
            >= 70 => "Healthy",
            >= 40 => "Degraded",
            _ => "Unhealthy"
        };

        return new HealthResult(status, score, warnings.ToArray());
    }
}
