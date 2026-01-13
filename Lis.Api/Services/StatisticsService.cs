using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class StatisticsService : IStatisticsService
{
    private readonly LisDbContext _context;

    public StatisticsService(LisDbContext context)
    {
        _context = context;
    }

    public async Task<WorkloadStatistics> GetWorkloadStatisticsAsync(DateTime startDate, DateTime endDate, int? userId, int? projectId)
    {
        var samplesQuery = _context.Samples
            .Where(s => s.CreatedAt >= startDate && s.CreatedAt <= endDate);

        var resultsQuery = _context.TestResults
            .Where(r => r.CreatedAt >= startDate && r.CreatedAt <= endDate);

        // TesterId 字段已删除，如果需要按用户筛选，可以使用其他字段
        // if (userId.HasValue)
        // {
        //     resultsQuery = resultsQuery.Where(r => r.TesterId == userId);
        // }

        if (projectId.HasValue)
        {
            resultsQuery = resultsQuery.Where(r => r.ProjectId == projectId);
        }

        var statistics = new WorkloadStatistics
        {
            TotalSamples = await samplesQuery.CountAsync(),
            TotalResults = await resultsQuery.CountAsync()
        };

        // 按项目统计
        var projectCounts = await resultsQuery
            .GroupBy(r => r.Project.Name)
            .Select(g => new { Project = g.Key, Count = g.Count() })
            .ToListAsync();

        statistics.ProjectCounts = projectCounts.ToDictionary(p => p.Project, p => p.Count);

        // 按人员统计 - TesterId 字段已删除，此功能需要重新实现
        // 暂时返回空字典
        statistics.UserCounts = new Dictionary<string, int>();

        return statistics;
    }

    public async Task<CriticalValueStatistics> GetCriticalValueStatisticsAsync(DateTime startDate, DateTime endDate)
    {
        var criticalValues = await _context.CriticalValues
            .Include(cv => cv.Result)
                .ThenInclude(r => r.Project)
            .Where(cv => cv.DetectedTime >= startDate && cv.DetectedTime <= endDate)
            .ToListAsync();

        var statistics = new CriticalValueStatistics
        {
            TotalCriticalValues = criticalValues.Count,
            NotifiedCount = criticalValues.Count(cv => cv.Status == CriticalValueStatus.Notified)
        };

        var projectCounts = criticalValues
            .GroupBy(cv => cv.Result.Project.Name)
            .ToDictionary(g => g.Key, g => g.Count());

        statistics.ProjectCounts = projectCounts;

        return statistics;
    }

    public async Task<TATStatistics> GetTATStatisticsAsync(DateTime startDate, DateTime endDate)
    {
        var results = await _context.TestResults
            .Include(r => r.Sample)
            .Include(r => r.Project)
            .Where(r => r.ReportTime.HasValue 
                && r.Sample.CollectionTime.HasValue
                && r.CreatedAt >= startDate && r.CreatedAt <= endDate)
            .ToListAsync();

        var tatList = results
            .Where(r => r.ReportTime.HasValue && r.Sample.CollectionTime.HasValue)
            .Select(r => (r.ReportTime!.Value - r.Sample.CollectionTime!.Value).TotalHours)
            .ToList();

        var statistics = new TATStatistics();

        if (tatList.Any())
        {
            statistics.AverageTAT = tatList.Average();
            statistics.MinTAT = tatList.Min();
            statistics.MaxTAT = tatList.Max();
        }

        // 按项目统计TAT
        var projectTATs = results
            .Where(r => r.ReportTime.HasValue && r.Sample.CollectionTime.HasValue)
            .GroupBy(r => r.Project.Name)
            .Select(g => new
            {
                Project = g.Key,
                TAT = g.Average(r => (r.ReportTime!.Value - r.Sample.CollectionTime!.Value).TotalHours)
            })
            .ToList();

        statistics.ProjectTATs = projectTATs.ToDictionary(p => p.Project, p => p.TAT);

        return statistics;
    }
}

