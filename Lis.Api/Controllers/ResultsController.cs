using Lis.Api.DTOs;
using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ResultsController : ControllerBase
{
    private readonly IResultService _resultService;

    public ResultsController(IResultService resultService)
    {
        _resultService = resultService;
    }

    /// <summary>
    /// 获取所有检验结果
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<TestResult>>> GetAllResults()
    {
        var results = await _resultService.GetAllResultsAsync();
        return Ok(results);
    }

    /// <summary>
    /// 根据样本ID获取所有结果
    /// </summary>
    [HttpGet("sample/{sampleId}")]
    public async Task<ActionResult<List<TestResult>>> GetResultsBySample(int sampleId)
    {
        var results = await _resultService.GetResultsBySampleIdAsync(sampleId);
        return Ok(results);
    }

    /// <summary>
    /// 根据ID获取结果
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TestResult>> GetResult(int id)
    {
        var result = await _resultService.GetResultByIdAsync(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// 创建检验结果
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "检验医师,技术员")]
    public async Task<ActionResult<TestResult>> CreateResult([FromBody] CreateResultDto dto)
    {
        var result = new TestResult
        {
            SampleId = dto.SampleId,
            ProjectId = dto.ProjectId,
            ResultValue = dto.ResultValue,
            Unit = dto.Unit,
            Note = dto.Note,
            InstrumentId = dto.InstrumentId,
            InstrumentName = dto.InstrumentName
        };

        var createdResult = await _resultService.CreateResultAsync(result);
        return CreatedAtAction(nameof(GetResult), new { id = createdResult.Id }, createdResult);
    }

    /// <summary>
    /// 更新检验结果（结果修正留痕）
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "检验医师,检验医师,审核员")]
    public async Task<ActionResult<TestResult>> UpdateResult(int id, [FromBody] UpdateResultDto dto)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = new TestResult
            {
                ResultValue = dto.ResultValue,
                Unit = dto.Unit,
                Note = dto.Note
            };

            var updatedResult = await _resultService.UpdateResultAsync(id, result, userId, dto.Reason);
            return Ok(updatedResult);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// 审核结果（初审）
    /// </summary>
    [HttpPost("{id}/review/first")]
    [Authorize(Roles = "检验医师,审核员")]
    public async Task<IActionResult> FirstReview(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _resultService.ReviewResultAsync(id, userId, ReviewLevel.First);
        if (!result)
            return NotFound();
        return Ok(new { Message = "First review completed" });
    }

    /// <summary>
    /// 审核结果（复审）
    /// </summary>
    [HttpPost("{id}/review/second")]
    [Authorize(Roles = "检验医师,审核员")]
    public async Task<IActionResult> SecondReview(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _resultService.ReviewResultAsync(id, userId, ReviewLevel.Second);
        if (!result)
            return NotFound();
        return Ok(new { Message = "Second review completed" });
    }

    /// <summary>
    /// 审核结果（终审）
    /// </summary>
    [HttpPost("{id}/review/final")]
    [Authorize(Roles = "检验医师,检验医师")]
    public async Task<IActionResult> FinalReview(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _resultService.ReviewResultAsync(id, userId, ReviewLevel.Final);
        if (!result)
            return NotFound();
        return Ok(new { Message = "Final review completed" });
    }

    /// <summary>
    /// 发布结果
    /// </summary>
    [HttpPost("{id}/report")]
    [Authorize(Roles = "检验医师,报告员")]
    public async Task<IActionResult> ReportResult(int id)
    {
        var result = await _resultService.ReportResultAsync(id);
        if (!result)
            return BadRequest(new { Message = "Result not ready for reporting" });
        return Ok(new { Message = "Result reported successfully" });
    }

    /// <summary>
    /// 获取所有危急值
    /// </summary>
    [HttpGet("critical-values")]
    public async Task<ActionResult<List<CriticalValue>>> GetCriticalValues()
    {
        var criticalValues = await _resultService.GetCriticalValuesAsync();
        return Ok(criticalValues);
    }

    /// <summary>
    /// 处理危急值
    /// </summary>
    [HttpPost("critical-values/{id}/handle")]
    [Authorize(Roles = "检验医师,审核员")]
    public async Task<IActionResult> HandleCriticalValue(int id, [FromBody] HandleCriticalValueDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _resultService.HandleCriticalValueAsync(id, dto.Doctor, dto.Phone, dto.Note, userId);
        if (!result)
            return NotFound();
        return Ok(new { Message = "Critical value handled successfully" });
    }
}

