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
public class ReagentsController : ControllerBase
{
    private readonly IReagentService _reagentService;

    public ReagentsController(IReagentService reagentService)
    {
        _reagentService = reagentService;
    }

    /// <summary>
    /// 获取所有试剂
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Reagent>>> GetAllReagents()
    {
        var reagents = await _reagentService.GetAllReagentsAsync();
        return Ok(reagents);
    }

    /// <summary>
    /// 根据ID获取试剂
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Reagent>> GetReagent(int id)
    {
        var reagent = await _reagentService.GetReagentByIdAsync(id);
        if (reagent == null)
            return NotFound();
        return Ok(reagent);
    }

    /// <summary>
    /// 创建试剂
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<Reagent>> CreateReagent([FromBody] CreateReagentDto dto)
    {
        var reagent = new Reagent
        {
            Code = dto.Code,
            Name = dto.Name,
            Manufacturer = dto.Manufacturer,
            LotNumber = dto.LotNumber,
            ProductionDate = dto.ProductionDate,
            ExpiryDate = dto.ExpiryDate,
            OpenDate = dto.OpenDate,
            OpenExpiryDays = dto.OpenExpiryDays,
            Quantity = dto.Quantity,
            Unit = dto.Unit,
            MinStock = dto.MinStock
        };

        var createdReagent = await _reagentService.CreateReagentAsync(reagent);
        return CreatedAtAction(nameof(GetReagent), new { id = createdReagent.Id }, createdReagent);
    }

    /// <summary>
    /// 更新试剂
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<Reagent>> UpdateReagent(int id, [FromBody] UpdateReagentDto dto)
    {
        try
        {
            var reagent = new Reagent
            {
                Name = dto.Name,
                Manufacturer = dto.Manufacturer,
                LotNumber = dto.LotNumber,
                ProductionDate = dto.ProductionDate,
                ExpiryDate = dto.ExpiryDate,
                OpenDate = dto.OpenDate,
                OpenExpiryDays = dto.OpenExpiryDays,
                Quantity = dto.Quantity,
                Unit = dto.Unit,
                MinStock = dto.MinStock
            };

            var updatedReagent = await _reagentService.UpdateReagentAsync(id, reagent);
            return Ok(updatedReagent);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// 使用试剂（自动扣减）
    /// </summary>
    [HttpPost("{id}/use")]
    [Authorize(Roles = "检验医师,技术员")]
    public async Task<IActionResult> UseReagent(int id, [FromBody] UseReagentDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _reagentService.UseReagentAsync(id, dto.ProjectId, dto.Quantity, userId);
        if (!result)
            return BadRequest(new { Message = "Insufficient reagent stock" });
        return Ok(new { Message = "Reagent used successfully" });
    }

    /// <summary>
    /// 获取库存不足的试剂
    /// </summary>
    [HttpGet("low-stock")]
    public async Task<ActionResult<List<Reagent>>> GetLowStockReagents()
    {
        var reagents = await _reagentService.GetLowStockReagentsAsync();
        return Ok(reagents);
    }

    /// <summary>
    /// 获取已过期的试剂
    /// </summary>
    [HttpGet("expired")]
    public async Task<ActionResult<List<Reagent>>> GetExpiredReagents()
    {
        var reagents = await _reagentService.GetExpiredReagentsAsync();
        return Ok(reagents);
    }
}

