using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SystemConfigsController : ControllerBase
{
    private readonly ISystemConfigService _configService;

    public SystemConfigsController(ISystemConfigService configService)
    {
        _configService = configService;
    }

    /// <summary>
    /// 获取所有系统配置
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<List<SystemConfig>>> GetAllConfigs()
    {
        var configs = await _configService.GetAllConfigsAsync();
        return Ok(configs);
    }

    /// <summary>
    /// 根据键获取配置值
    /// </summary>
    [HttpGet("{key}")]
    public async Task<ActionResult<string>> GetConfigValue(string key)
    {
        var value = await _configService.GetConfigValueAsync(key);
        if (value == null)
            return NotFound();
        return Ok(new { Key = key, Value = value });
    }

    /// <summary>
    /// 创建或更新配置
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<SystemConfig>> CreateOrUpdateConfig([FromBody] CreateOrUpdateConfigDto dto)
    {
        var config = await _configService.CreateOrUpdateConfigAsync(dto.Key, dto.Value, dto.Category);
        return Ok(config);
    }

    /// <summary>
    /// 删除配置
    /// </summary>
    [HttpDelete("{key}")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> DeleteConfig(string key)
    {
        var result = await _configService.DeleteConfigAsync(key);
        if (!result)
            return NotFound();
        return NoContent();
    }
}

public class CreateOrUpdateConfigDto
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Category { get; set; }
}

