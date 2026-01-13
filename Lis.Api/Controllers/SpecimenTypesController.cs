using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SpecimenTypesController : ControllerBase
{
    private readonly ISpecimenTypeService _specimenTypeService;

    public SpecimenTypesController(ISpecimenTypeService specimenTypeService)
    {
        _specimenTypeService = specimenTypeService;
    }

    /// <summary>
    /// 获取所有标本类型
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<SpecimenType>>> GetAllSpecimenTypes()
    {
        var types = await _specimenTypeService.GetAllSpecimenTypesAsync();
        return Ok(types);
    }

    /// <summary>
    /// 根据ID获取标本类型
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<SpecimenType>> GetSpecimenType(int id)
    {
        var type = await _specimenTypeService.GetSpecimenTypeByIdAsync(id);
        if (type == null)
            return NotFound();
        return Ok(type);
    }

    /// <summary>
    /// 创建标本类型
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<SpecimenType>> CreateSpecimenType([FromBody] SpecimenType specimenType)
    {
        var created = await _specimenTypeService.CreateSpecimenTypeAsync(specimenType);
        return CreatedAtAction(nameof(GetSpecimenType), new { id = created.Id }, created);
    }

    /// <summary>
    /// 更新标本类型
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<SpecimenType>> UpdateSpecimenType(int id, [FromBody] SpecimenType specimenType)
    {
        try
        {
            var updated = await _specimenTypeService.UpdateSpecimenTypeAsync(id, specimenType);
            return Ok(updated);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// 删除标本类型
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> DeleteSpecimenType(int id)
    {
        var result = await _specimenTypeService.DeleteSpecimenTypeAsync(id);
        if (!result)
            return NotFound();
        return NoContent();
    }
}

