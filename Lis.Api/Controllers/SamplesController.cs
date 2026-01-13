using Lis.Api.DTOs;
using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SamplesController : ControllerBase
{
    private readonly ISampleService _sampleService;

    public SamplesController(ISampleService sampleService)
    {
        _sampleService = sampleService;
    }

    /// <summary>
    /// 获取所有样本
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Sample>>> GetAllSamples()
    {
        var samples = await _sampleService.GetAllSamplesAsync();
        return Ok(samples);
    }

    /// <summary>
    /// 根据ID获取样本
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Sample>> GetSample(int id)
    {
        var sample = await _sampleService.GetSampleByIdAsync(id);
        if (sample == null)
            return NotFound();
        return Ok(sample);
    }

    /// <summary>
    /// 根据条形码获取样本
    /// </summary>
    [HttpGet("barcode/{barcode}")]
    public async Task<ActionResult<Sample>> GetSampleByBarcode(string barcode)
    {
        var sample = await _sampleService.GetSampleByBarcodeAsync(barcode);
        if (sample == null)
            return NotFound();
        return Ok(sample);
    }

    /// <summary>
    /// 创建样本
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "检验医师,采样员")]
    public async Task<ActionResult<Sample>> CreateSample([FromBody] CreateSampleDto dto)
    {
        var sample = new Sample
        {
            PatientId = dto.PatientId,
            PatientName = dto.PatientName,
            Gender = dto.Gender,
            BirthDate = dto.BirthDate,
            Age = dto.Age,
            Department = dto.Department,
            BedNo = dto.BedNo,
            ApplicationNo = dto.ApplicationNo,
            CollectionTime = dto.CollectionTime ?? DateTime.UtcNow,
            Status = SampleStatus.PendingCollection, // 创建时应该是待采集
            CollectorId = dto.CollectorId
        };

        var createdSample = await _sampleService.CreateSampleAsync(sample);
        return CreatedAtAction(nameof(GetSample), new { id = createdSample.Id }, createdSample);
    }

    /// <summary>
    /// 样本登记（包含项目）
    /// </summary>
    [HttpPost("register")]
    [Authorize(Roles = "检验医师,采样员")]
    public async Task<ActionResult<Sample>> RegisterSample([FromBody] RegisterSampleDto dto)
    {
        var sample = new Sample
        {
            PatientId = dto.PatientId,
            PatientName = dto.PatientName,
            Gender = dto.Gender,
            BirthDate = dto.BirthDate,
            Age = dto.Age,
            Department = dto.Department,
            BedNo = dto.BedNo,
            ApplicationNo = dto.ApplicationNo,
            CollectionTime = dto.CollectionTime ?? DateTime.UtcNow,
            Status = SampleStatus.PendingCollection, // 登记时应该是待采集
            CollectorId = dto.CollectorId
        };

        var result = await _sampleService.RegisterSampleAsync(sample, dto.ProjectIds);
        if (!result)
            return BadRequest();

        return CreatedAtAction(nameof(GetSample), new { id = sample.Id }, sample);
    }

    /// <summary>
    /// 更新样本
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "检验医师,采样员")]
    public async Task<ActionResult<Sample>> UpdateSample(int id, [FromBody] UpdateSampleDto dto)
    {
        try
        {
            var sample = new Sample
            {
                PatientId = dto.PatientId,
                PatientName = dto.PatientName,
                Gender = dto.Gender,
                BirthDate = dto.BirthDate,
                Age = dto.Age,
                Department = dto.Department,
                BedNo = dto.BedNo,
                ApplicationNo = dto.ApplicationNo,
                CollectionTime = dto.CollectionTime,
                AbnormalNote = dto.AbnormalNote
            };

            var updatedSample = await _sampleService.UpdateSampleAsync(id, sample);
            return Ok(updatedSample);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// 更新样本状态
    /// </summary>
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateSampleStatus(int id, [FromBody] UpdateSampleStatusDto dto)
    {
        var result = await _sampleService.UpdateSampleStatusAsync(id, dto.Status);
        if (!result)
            return NotFound();
        return Ok(new { Message = "Status updated successfully" });
    }

    /// <summary>
    /// 接收样本
    /// </summary>
    [HttpPost("{id}/receive")]
    [Authorize(Roles = "检验医师,技术员")]
    public async Task<IActionResult> ReceiveSample(int id, [FromBody] ReceiveSampleDto dto)
    {
        var result = await _sampleService.ReceiveSampleAsync(id, dto.ReceiverId);
        if (!result)
            return NotFound();
        return Ok(new { Message = "Sample received successfully" });
    }
}

