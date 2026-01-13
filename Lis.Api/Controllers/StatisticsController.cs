using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StatisticsController : ControllerBase
{
    private readonly IStatisticsService _statisticsService;

    public StatisticsController(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    /// <summary>
    /// 将 DateTime 转换为 UTC（PostgreSQL 要求）
    /// </summary>
    private static DateTime ToUtc(DateTime dateTime)
    {
        if (dateTime.Kind == DateTimeKind.Utc)
            return dateTime;
        if (dateTime.Kind == DateTimeKind.Unspecified)
            return DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
        return dateTime.ToUniversalTime();
    }

    /// <summary>
    /// 获取工作量统计
    /// </summary>
    [HttpGet("workload")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<WorkloadStatistics>> GetWorkloadStatistics(
        [FromQuery] DateTime startDate, 
        [FromQuery] DateTime endDate,
        [FromQuery] int? userId,
        [FromQuery] int? projectId)
    {
        var utcStartDate = ToUtc(startDate);
        var utcEndDate = ToUtc(endDate);
        var statistics = await _statisticsService.GetWorkloadStatisticsAsync(utcStartDate, utcEndDate, userId, projectId);
        return Ok(statistics);
    }

    /// <summary>
    /// 获取危急值统计
    /// </summary>
    [HttpGet("critical-values")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<CriticalValueStatistics>> GetCriticalValueStatistics(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var utcStartDate = ToUtc(startDate);
        var utcEndDate = ToUtc(endDate);
        var statistics = await _statisticsService.GetCriticalValueStatisticsAsync(utcStartDate, utcEndDate);
        return Ok(statistics);
    }

    /// <summary>
    /// 获取TAT（样本周转时间）统计
    /// </summary>
    [HttpGet("tat")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<TATStatistics>> GetTATStatistics(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var utcStartDate = ToUtc(startDate);
        var utcEndDate = ToUtc(endDate);
        var statistics = await _statisticsService.GetTATStatisticsAsync(utcStartDate, utcEndDate);
        return Ok(statistics);
    }
}

