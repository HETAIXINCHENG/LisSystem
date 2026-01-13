using Lis.Api.DTOs;
using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QualityControlController : ControllerBase
{
    private readonly IQualityControlService _qcService;

    public QualityControlController(IQualityControlService qcService)
    {
        _qcService = qcService;
    }

    /// <summary>
    /// 获取所有质控数据
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<QualityControlData>>> GetAllQCData()
    {
        var qcData = await _qcService.GetAllQCDataAsync();
        return Ok(qcData);
    }

    /// <summary>
    /// 获取质控数据（按项目筛选）
    /// </summary>
    [HttpGet("data")]
    public async Task<ActionResult<List<QualityControlData>>> GetQCData([FromQuery] int projectId, 
        [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var qcData = await _qcService.GetQCDataAsync(projectId, startDate, endDate);
        return Ok(qcData);
    }

    /// <summary>
    /// 添加质控数据
    /// </summary>
    [HttpPost("data")]
    [Authorize(Roles = "检验医师,技术员")]
    public async Task<ActionResult<QualityControlData>> AddQCData([FromBody] CreateQCDto dto)
    {
        var qcData = new QualityControlData
        {
            ProjectId = dto.ProjectId,
            ControlLevel = dto.ControlLevel,
            ControlLot = dto.ControlLot,
            ResultValue = dto.ResultValue,
            TestDate = dto.TestDate ?? DateTime.UtcNow,
            InstrumentId = dto.InstrumentId,
            TesterId = dto.TesterId
        };

        var createdQC = await _qcService.AddQCDataAsync(qcData);
        return Ok(createdQC);
    }

    /// <summary>
    /// 评估质控数据
    /// </summary>
    [HttpPost("data/{id}/evaluate")]
    [Authorize(Roles = "检验医师,检验医师")]
    public async Task<IActionResult> EvaluateQC(int id)
    {
        var result = await _qcService.EvaluateQCAsync(id);
        if (!result)
            return NotFound();
        return Ok(new { Message = "QC evaluated successfully" });
    }

    /// <summary>
    /// 获取质控规则
    /// </summary>
    [HttpGet("rules")]
    public async Task<ActionResult<List<QualityControlRule>>> GetQCRules([FromQuery] int projectId)
    {
        var rules = await _qcService.GetQCRulesAsync(projectId);
        return Ok(rules);
    }

    /// <summary>
    /// 添加质控规则
    /// </summary>
    [HttpPost("rules")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<QualityControlRule>> AddQCRule([FromBody] CreateQCRuleDto dto)
    {
        var rule = new QualityControlRule
        {
            ProjectId = dto.ProjectId,
            RuleName = dto.RuleName,
            Description = dto.Description,
            Mean = dto.Mean,
            SD = dto.SD,
            CV = dto.CV,
            IsEnabled = true
        };

        var createdRule = await _qcService.AddQCRuleAsync(rule);
        return Ok(createdRule);
    }
}

