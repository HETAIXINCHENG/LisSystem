using Lis.Api.DTOs;
using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>
    /// 获取所有报告
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Report>>> GetAllReports()
    {
        var reports = await _reportService.GetAllReportsAsync();
        return Ok(reports);
    }

    /// <summary>
    /// 根据ID获取报告
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Report>> GetReport(int id)
    {
        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null)
            return NotFound();
        return Ok(report);
    }

    /// <summary>
    /// 根据样本ID获取报告
    /// </summary>
    [HttpGet("sample/{sampleId}")]
    public async Task<ActionResult<Report>> GetReportBySample(int sampleId)
    {
        var report = await _reportService.GetReportBySampleIdAsync(sampleId);
        if (report == null)
            return NotFound();
        return Ok(report);
    }

    /// <summary>
    /// 生成报告
    /// </summary>
    [HttpPost("generate")]
    [Authorize(Roles = "检验医师,审核者")]
    public async Task<ActionResult<Report>> GenerateReport([FromBody] GenerateReportDto dto)
    {
        try
        {
            var report = await _reportService.GenerateReportAsync(dto.SampleId, dto.ReportType ?? "PDF");
            return Ok(report);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = "生成报告时发生错误", Error = ex.Message });
        }
    }

    /// <summary>
    /// 发布报告
    /// </summary>
    [HttpPost("{id}/publish")]
    [Authorize(Roles = "检验医师,报告员")]
    public async Task<IActionResult> PublishReport(int id)
    {
        var result = await _reportService.PublishReportAsync(id);
        if (!result)
            return NotFound();
        return Ok(new { Message = "Report published successfully" });
    }

    /// <summary>
    /// 打印报告
    /// </summary>
    [HttpPost("{id}/print")]
    [Authorize(Roles = "检验医师,报告员")]
    public async Task<IActionResult> PrintReport(int id, [FromBody] PrintReportDto dto)
    {
        var result = await _reportService.PrintReportAsync(id, dto.Location);
        if (!result)
            return NotFound();
        return Ok(new { Message = "Report printed successfully" });
    }
}

