using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "检验医师")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogsController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    /// <summary>
    /// 获取操作日志
    /// </summary>
    [HttpGet]
    public async Task<ActionResult> GetAuditLogs(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int? userId,
        [FromQuery] string? entityType)
    {
        var logs = await _auditLogService.GetAuditLogsAsync(startDate, endDate, userId, entityType);
        return Ok(logs);
    }
}

