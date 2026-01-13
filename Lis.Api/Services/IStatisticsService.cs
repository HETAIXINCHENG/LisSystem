using Lis.Api.Models;

namespace Lis.Api.Services;

public interface IStatisticsService
{
    Task<WorkloadStatistics> GetWorkloadStatisticsAsync(DateTime startDate, DateTime endDate, int? userId, int? projectId);
    Task<CriticalValueStatistics> GetCriticalValueStatisticsAsync(DateTime startDate, DateTime endDate);
    Task<TATStatistics> GetTATStatisticsAsync(DateTime startDate, DateTime endDate);
}

public class WorkloadStatistics
{
    public int TotalSamples { get; set; }
    public int TotalResults { get; set; }
    public Dictionary<string, int> ProjectCounts { get; set; } = new();
    public Dictionary<string, int> UserCounts { get; set; } = new();
}

public class CriticalValueStatistics
{
    public int TotalCriticalValues { get; set; }
    public int NotifiedCount { get; set; }
    public Dictionary<string, int> ProjectCounts { get; set; } = new();
}

public class TATStatistics
{
    public double AverageTAT { get; set; } // 平均周转时间（小时）
    public double MinTAT { get; set; }
    public double MaxTAT { get; set; }
    public Dictionary<string, double> ProjectTATs { get; set; } = new();
}

