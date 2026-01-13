using Lis.Api.DTOs;
using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TestRequestsController : ControllerBase
{
    private readonly ITestRequestService _testRequestService;

    public TestRequestsController(ITestRequestService testRequestService)
    {
        _testRequestService = testRequestService;
    }

    /// <summary>
    /// 获取所有申请单
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<TestRequest>>> GetAllRequests()
    {
        var requests = await _testRequestService.GetAllRequestsAsync();
        return Ok(requests);
    }

    /// <summary>
    /// 根据ID获取申请单
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TestRequest>> GetRequest(int id)
    {
        var request = await _testRequestService.GetRequestByIdAsync(id);
        if (request == null)
            return NotFound();
        return Ok(request);
    }

    /// <summary>
    /// 创建申请单
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "检验医师,采样员")]
    public async Task<ActionResult<TestRequest>> CreateRequest([FromBody] CreateTestRequestDto dto)
    {
        var request = new TestRequest
        {
            PatientId = dto.PatientId,
            PatientName = dto.PatientName,
            Gender = dto.Gender,
            BirthDate = dto.BirthDate,
            Age = dto.Age,
            Department = dto.Department,
            BedNo = dto.BedNo,
            DoctorName = dto.DoctorName,
            DoctorCode = dto.DoctorCode,
            SpecimenTypeId = dto.SpecimenTypeId,
            CollectionTime = dto.CollectionTime,
            ClinicalDiagnosis = dto.ClinicalDiagnosis,
            ClinicalSymptoms = dto.ClinicalSymptoms,
            Remark = dto.Remark,
            RequestTime = DateTime.UtcNow
        };

        // 添加项目
        request.TestRequestProjects = dto.ProjectIds.Select(pid => new TestRequestProject
        {
            ProjectId = pid
        }).ToList();

        var createdRequest = await _testRequestService.CreateRequestAsync(request);
        return CreatedAtAction(nameof(GetRequest), new { id = createdRequest.Id }, createdRequest);
    }

    /// <summary>
    /// 更新申请单
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "检验医师,采样员")]
    public async Task<ActionResult<TestRequest>> UpdateRequest(int id, [FromBody] UpdateTestRequestDto dto)
    {
        try
        {
            var request = new TestRequest
            {
                PatientId = dto.PatientId,
                PatientName = dto.PatientName,
                Gender = dto.Gender,
                BirthDate = dto.BirthDate,
                Age = dto.Age,
                Department = dto.Department,
                BedNo = dto.BedNo,
                DoctorName = dto.DoctorName,
                DoctorCode = dto.DoctorCode,
                SpecimenTypeId = dto.SpecimenTypeId,
                CollectionTime = dto.CollectionTime,
                ClinicalDiagnosis = dto.ClinicalDiagnosis,
                ClinicalSymptoms = dto.ClinicalSymptoms,
                Remark = dto.Remark
            };

            request.TestRequestProjects = dto.ProjectIds.Select(pid => new TestRequestProject
            {
                ProjectId = pid
            }).ToList();

            var updatedRequest = await _testRequestService.UpdateRequestAsync(id, request);
            return Ok(updatedRequest);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// 删除申请单
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> DeleteRequest(int id)
    {
        var result = await _testRequestService.DeleteRequestAsync(id);
        if (!result)
            return NotFound();
        return NoContent();
    }

    /// <summary>
    /// 批准申请单（自动创建样本）
    /// </summary>
    [HttpPost("{id}/approve")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> ApproveRequest(int id, [FromBody] ApproveRequestDto? dto = null)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            var collectorId = dto?.CollectorId;
            var result = await _testRequestService.ApproveRequestAsync(id, userId, collectorId);
            if (!result)
                return NotFound(new { Message = "申请单未找到" });
            return Ok(new { Message = "申请单已批准，样本已自动创建" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            // 返回详细错误信息以便调试
            return StatusCode(500, new { Message = $"批准申请单失败: {ex.Message}" });
        }
    }

    /// <summary>
    /// 取消申请单
    /// </summary>
    [HttpPost("{id}/cancel")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> CancelRequest(int id)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var result = await _testRequestService.CancelRequestAsync(id, userId);
        if (!result)
            return NotFound();
        return Ok(new { Message = "Request cancelled successfully" });
    }

    /// <summary>
    /// 从申请单创建样本
    /// </summary>
    [HttpPost("{id}/create-sample")]
    [Authorize(Roles = "检验医师,采样员")]
    public async Task<ActionResult<Sample>> CreateSampleFromRequest(int id, [FromBody] CreateSampleFromRequestDto? dto = null)
    {
        try
        {
            var collectorId = dto?.CollectorId;
            var sampleService = HttpContext.RequestServices.GetRequiredService<ISampleService>();
            var sample = await sampleService.CreateSampleFromRequestAsync(id, collectorId);
            return Ok(sample);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}

