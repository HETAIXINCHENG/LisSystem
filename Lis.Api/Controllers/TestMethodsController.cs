using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TestMethodsController : ControllerBase
{
    private readonly ITestMethodService _testMethodService;

    public TestMethodsController(ITestMethodService testMethodService)
    {
        _testMethodService = testMethodService;
    }

    /// <summary>
    /// 获取所有检验方法
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<TestMethod>>> GetAllTestMethods()
    {
        var methods = await _testMethodService.GetAllTestMethodsAsync();
        return Ok(methods);
    }

    /// <summary>
    /// 根据ID获取检验方法
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TestMethod>> GetTestMethod(int id)
    {
        var method = await _testMethodService.GetTestMethodByIdAsync(id);
        if (method == null)
            return NotFound();
        return Ok(method);
    }

    /// <summary>
    /// 根据项目ID获取检验方法
    /// </summary>
    [HttpGet("project/{projectId}")]
    public async Task<ActionResult<List<TestMethod>>> GetMethodsByProject(int projectId)
    {
        var methods = await _testMethodService.GetMethodsByProjectIdAsync(projectId);
        return Ok(methods);
    }

    /// <summary>
    /// 创建检验方法
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<TestMethod>> CreateTestMethod([FromBody] TestMethod testMethod)
    {
        var created = await _testMethodService.CreateTestMethodAsync(testMethod);
        return CreatedAtAction(nameof(GetTestMethod), new { id = created.Id }, created);
    }

    /// <summary>
    /// 更新检验方法
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<TestMethod>> UpdateTestMethod(int id, [FromBody] TestMethod testMethod)
    {
        try
        {
            var updated = await _testMethodService.UpdateTestMethodAsync(id, testMethod);
            return Ok(updated);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// 删除检验方法
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> DeleteTestMethod(int id)
    {
        var result = await _testMethodService.DeleteTestMethodAsync(id);
        if (!result)
            return NotFound();
        return NoContent();
    }

    /// <summary>
    /// 为项目分配检验方法
    /// </summary>
    [HttpPost("project/{projectId}/method/{methodId}")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> AssignMethodToProject(int projectId, int methodId, [FromQuery] bool isDefault = false)
    {
        var result = await _testMethodService.AssignMethodToProjectAsync(projectId, methodId, isDefault);
        if (!result)
            return BadRequest(new { Message = "Method already assigned or invalid" });
        return Ok(new { Message = "Method assigned successfully" });
    }
}

