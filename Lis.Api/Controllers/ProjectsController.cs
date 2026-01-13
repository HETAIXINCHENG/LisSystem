using Lis.Api.DTOs;
using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    /// <summary>
    /// 获取所有检验项目
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Project>>> GetAllProjects()
    {
        var projects = await _projectService.GetAllProjectsAsync();
        return Ok(projects);
    }

    /// <summary>
    /// 根据ID获取检验项目
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Project>> GetProject(int id)
    {
        var project = await _projectService.GetProjectByIdAsync(id);
        if (project == null)
            return NotFound();
        return Ok(project);
    }

    /// <summary>
    /// 创建检验项目
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<Project>> CreateProject([FromBody] CreateProjectDto dto)
    {
        var project = new Project
        {
            Code = dto.Code,
            Name = dto.Name,
            Unit = dto.Unit,
            DataType = dto.DataType,
            Category = dto.Category,
            MinValue = dto.MinValue,
            MaxValue = dto.MaxValue,
            CriticalLow = dto.CriticalLow,
            CriticalHigh = dto.CriticalHigh,
            IsActive = true
        };

        var createdProject = await _projectService.CreateProjectAsync(project);
        return CreatedAtAction(nameof(GetProject), new { id = createdProject.Id }, createdProject);
    }

    /// <summary>
    /// 更新检验项目
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<Project>> UpdateProject(int id, [FromBody] UpdateProjectDto dto)
    {
        try
        {
            var project = new Project
            {
                Name = dto.Name,
                Unit = dto.Unit,
                DataType = dto.DataType,
                Category = dto.Category,
                MinValue = dto.MinValue,
                MaxValue = dto.MaxValue,
                CriticalLow = dto.CriticalLow,
                CriticalHigh = dto.CriticalHigh,
                IsActive = dto.IsActive
            };

            var updatedProject = await _projectService.UpdateProjectAsync(id, project);
            return Ok(updatedProject);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// 删除检验项目（软删除）
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var result = await _projectService.DeleteProjectAsync(id);
        if (!result)
            return NotFound();
        return NoContent();
    }

    /// <summary>
    /// 获取所有检验套餐
    /// </summary>
    [HttpGet("packages")]
    public async Task<ActionResult<List<ProjectPackage>>> GetAllPackages()
    {
        var packages = await _projectService.GetAllPackagesAsync();
        return Ok(packages);
    }

    /// <summary>
    /// 创建检验套餐
    /// </summary>
    [HttpPost("packages")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<ProjectPackage>> CreatePackage([FromBody] CreatePackageDto dto)
    {
        var package = new ProjectPackage
        {
            Code = dto.Code,
            Name = dto.Name,
            Department = dto.Department,
            DiseaseType = dto.DiseaseType,
            Description = dto.Description,
            IsActive = true
        };

        var createdPackage = await _projectService.CreatePackageAsync(package, dto.ProjectIds);
        return CreatedAtAction(nameof(GetAllPackages), createdPackage);
    }

    /// <summary>
    /// 获取项目参考范围
    /// </summary>
    [HttpGet("{id}/reference-ranges")]
    public async Task<ActionResult<List<ProjectReferenceRange>>> GetReferenceRanges(int id)
    {
        var ranges = await _projectService.GetReferenceRangesAsync(id);
        return Ok(ranges);
    }

    /// <summary>
    /// 添加参考范围
    /// </summary>
    [HttpPost("{id}/reference-ranges")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<ProjectReferenceRange>> AddReferenceRange(int id, [FromBody] CreateReferenceRangeDto dto)
    {
        var range = new ProjectReferenceRange
        {
            ProjectId = id,
            Gender = dto.Gender,
            MinAge = dto.MinAge,
            MaxAge = dto.MaxAge,
            MinPregnancyWeek = dto.MinPregnancyWeek,
            MaxPregnancyWeek = dto.MaxPregnancyWeek,
            ReferenceLow = dto.ReferenceLow,
            ReferenceHigh = dto.ReferenceHigh,
            Description = dto.Description
        };

        var createdRange = await _projectService.AddReferenceRangeAsync(range);
        return Ok(createdRange);
    }
}
