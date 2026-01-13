using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AutoReviewRulesController : ControllerBase
{
    private readonly IAutoReviewRuleService _autoReviewRuleService;

    public AutoReviewRulesController(IAutoReviewRuleService autoReviewRuleService)
    {
        _autoReviewRuleService = autoReviewRuleService;
    }

    /// <summary>
    /// 获取所有自动审核规则
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<AutoReviewRule>>> GetAllRules()
    {
        var rules = await _autoReviewRuleService.GetAllRulesAsync();
        return Ok(rules);
    }

    /// <summary>
    /// 根据ID获取规则
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AutoReviewRule>> GetRule(int id)
    {
        var rule = await _autoReviewRuleService.GetRuleByIdAsync(id);
        if (rule == null)
            return NotFound();
        return Ok(rule);
    }

    /// <summary>
    /// 根据项目ID获取规则
    /// </summary>
    [HttpGet("project/{projectId}")]
    public async Task<ActionResult<List<AutoReviewRule>>> GetRulesByProject(int projectId)
    {
        var rules = await _autoReviewRuleService.GetRulesByProjectIdAsync(projectId);
        return Ok(rules);
    }

    /// <summary>
    /// 创建自动审核规则
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<AutoReviewRule>> CreateRule([FromBody] AutoReviewRule rule)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        rule.CreatedBy = userId;
        var created = await _autoReviewRuleService.CreateRuleAsync(rule);
        return CreatedAtAction(nameof(GetRule), new { id = created.Id }, created);
    }

    /// <summary>
    /// 更新自动审核规则
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<AutoReviewRule>> UpdateRule(int id, [FromBody] AutoReviewRule rule)
    {
        try
        {
            var updated = await _autoReviewRuleService.UpdateRuleAsync(id, rule);
            return Ok(updated);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// 删除自动审核规则
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> DeleteRule(int id)
    {
        var result = await _autoReviewRuleService.DeleteRuleAsync(id);
        if (!result)
            return NotFound();
        return NoContent();
    }

    /// <summary>
    /// 启用/禁用规则
    /// </summary>
    [HttpPost("{id}/toggle")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> ToggleRule(int id, [FromBody] bool enabled)
    {
        var result = await _autoReviewRuleService.ToggleRuleAsync(id, enabled);
        if (!result)
            return NotFound();
        return Ok(new { Message = $"Rule {(enabled ? "enabled" : "disabled")} successfully" });
    }
}

