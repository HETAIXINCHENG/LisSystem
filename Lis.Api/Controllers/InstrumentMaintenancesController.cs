using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InstrumentMaintenancesController : ControllerBase
{
    private readonly IInstrumentMaintenanceService _maintenanceService;

    public InstrumentMaintenancesController(IInstrumentMaintenanceService maintenanceService)
    {
        _maintenanceService = maintenanceService;
    }

    /// <summary>
    /// 获取所有维护记录
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<InstrumentMaintenance>>> GetAllMaintenances()
    {
        var maintenances = await _maintenanceService.GetAllMaintenancesAsync();
        return Ok(maintenances);
    }

    /// <summary>
    /// 根据仪器ID获取维护记录
    /// </summary>
    [HttpGet("instrument/{instrumentId}")]
    public async Task<ActionResult<List<InstrumentMaintenance>>> GetMaintenancesByInstrument(int instrumentId)
    {
        var maintenances = await _maintenanceService.GetMaintenancesByInstrumentIdAsync(instrumentId);
        return Ok(maintenances);
    }

    /// <summary>
    /// 获取即将到期的维护
    /// </summary>
    [HttpGet("upcoming")]
    public async Task<ActionResult<List<InstrumentMaintenance>>> GetUpcomingMaintenances([FromQuery] int days = 7)
    {
        var maintenances = await _maintenanceService.GetUpcomingMaintenancesAsync(days);
        return Ok(maintenances);
    }

    /// <summary>
    /// 根据ID获取维护记录
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<InstrumentMaintenance>> GetMaintenance(int id)
    {
        var maintenance = await _maintenanceService.GetMaintenanceByIdAsync(id);
        if (maintenance == null)
            return NotFound();
        return Ok(maintenance);
    }

    /// <summary>
    /// 创建维护记录
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<InstrumentMaintenance>> CreateMaintenance([FromBody] InstrumentMaintenance maintenance)
    {
        var created = await _maintenanceService.CreateMaintenanceAsync(maintenance);
        return CreatedAtAction(nameof(GetMaintenance), new { id = created.Id }, created);
    }

    /// <summary>
    /// 更新维护记录
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<InstrumentMaintenance>> UpdateMaintenance(int id, [FromBody] InstrumentMaintenance maintenance)
    {
        try
        {
            var updated = await _maintenanceService.UpdateMaintenanceAsync(id, maintenance);
            return Ok(updated);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// 删除维护记录
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> DeleteMaintenance(int id)
    {
        var result = await _maintenanceService.DeleteMaintenanceAsync(id);
        if (!result)
            return NotFound();
        return NoContent();
    }
}

