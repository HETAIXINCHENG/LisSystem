using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class ResultService : IResultService
{
    private readonly LisDbContext _context;
    private readonly IAuditLogService _auditLogService;

    public ResultService(LisDbContext context, IAuditLogService auditLogService)
    {
        _context = context;
        _auditLogService = auditLogService;
    }

    public async Task<List<TestResult>> GetAllResultsAsync()
    {
        return await _context.TestResults
            .Include(tr => tr.Project)
            .Include(tr => tr.Sample)
            .AsNoTracking()
            .OrderByDescending(tr => tr.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<TestResult>> GetResultsBySampleIdAsync(int sampleId)
    {
        return await _context.TestResults
            .Include(tr => tr.Project)
            .Include(tr => tr.FirstReviewer)
            .Include(tr => tr.SecondReviewer)
            .Include(tr => tr.FinalReviewer)
            .Where(tr => tr.SampleId == sampleId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<TestResult?> GetResultByIdAsync(int id)
    {
        return await _context.TestResults
            .Include(tr => tr.Project)
            .Include(tr => tr.Sample)
            .Include(tr => tr.ResultHistories)
            .FirstOrDefaultAsync(tr => tr.Id == id);
    }

    public async Task<TestResult> CreateResultAsync(TestResult result)
    {
        result.CreatedAt = DateTime.UtcNow;
        result.Status = ResultStatus.PendingReview;

        // 检查是否异常或危急值
        await CheckResultValue(result);

        _context.TestResults.Add(result);
        await _context.SaveChangesAsync();

        // 如果是危急值，创建危急值记录
        if (result.IsCritical)
        {
            var criticalValue = new CriticalValue
            {
                ResultId = result.Id,
                CriticalValueText = result.ResultValue,
                DetectedTime = DateTime.UtcNow,
                Status = CriticalValueStatus.Pending
            };
            _context.CriticalValues.Add(criticalValue);
            await _context.SaveChangesAsync();
        }

        return result;
    }

    public async Task<TestResult> UpdateResultAsync(int id, TestResult result, int userId, string? reason)
    {
        var existingResult = await _context.TestResults.FindAsync(id);
        if (existingResult == null)
            throw new KeyNotFoundException("Result not found");

        // 保存历史记录（结果修正留痕）
        var history = new ResultHistory
        {
            ResultId = existingResult.Id,
            OldValue = existingResult.ResultValue,
            NewValue = result.ResultValue,
            Reason = reason,
            ModifiedBy = userId,
            ModifiedAt = DateTime.UtcNow
        };
        _context.ResultHistories.Add(history);

        // 更新结果
        var wasEmpty = string.IsNullOrEmpty(existingResult.ResultValue);
        var nowHasValue = !string.IsNullOrEmpty(result.ResultValue);
        
        existingResult.ResultValue = result.ResultValue;
        existingResult.Unit = result.Unit;
        existingResult.Note = result.Note;
        existingResult.UpdatedAt = DateTime.UtcNow;

        // 如果从空值变为有值，状态应该变为待审核
        if (wasEmpty && nowHasValue && existingResult.Status == ResultStatus.Pending)
        {
            existingResult.Status = ResultStatus.PendingReview;
        }

        // 重新检查异常和危急值
        await CheckResultValue(existingResult);

        await _context.SaveChangesAsync();

        // 记录审计日志
        await _auditLogService.LogAsync(userId, "Update", "TestResult", id, 
            history.OldValue, history.NewValue, $"Result updated: {reason}");

        return existingResult;
    }

    public async Task<bool> ReviewResultAsync(int id, int reviewerId, ReviewLevel level)
    {
        var result = await _context.TestResults.FindAsync(id);
        if (result == null)
            return false;

        switch (level)
        {
            case ReviewLevel.First:
                result.FirstReviewerId = reviewerId;
                result.FirstReviewTime = DateTime.UtcNow;
                result.Status = ResultStatus.FirstReviewed;
                break;
            case ReviewLevel.Second:
                result.SecondReviewerId = reviewerId;
                result.SecondReviewTime = DateTime.UtcNow;
                result.Status = ResultStatus.SecondReviewed;
                break;
            case ReviewLevel.Final:
                result.FinalReviewerId = reviewerId;
                result.FinalReviewTime = DateTime.UtcNow;
                result.Status = ResultStatus.FinalReviewed;
                break;
        }

        result.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // 记录审计日志
        await _auditLogService.LogAsync(reviewerId, "Review", "TestResult", id, 
            null, null, $"{level} review completed");

        return true;
    }

    public async Task<bool> ReportResultAsync(int id)
    {
        var result = await _context.TestResults.FindAsync(id);
        if (result == null || result.Status != ResultStatus.FinalReviewed)
            return false;

        result.Status = ResultStatus.Reported;
        result.ReportTime = DateTime.UtcNow;
        result.UpdatedAt = DateTime.UtcNow;

        // 更新样本状态
        var sample = await _context.Samples.FindAsync(result.SampleId);
        if (sample != null)
        {
            sample.Status = SampleStatus.Reported;
            sample.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<CriticalValue>> GetCriticalValuesAsync()
    {
        return await _context.CriticalValues
            .Include(cv => cv.Result)
                .ThenInclude(r => r.Project)
            .Include(cv => cv.Result)
                .ThenInclude(r => r.Sample)
            .Include(cv => cv.NotifiedByUser)
            .Where(cv => cv.Status == CriticalValueStatus.Pending)
            .OrderByDescending(cv => cv.DetectedTime)
            .ToListAsync();
    }

    public async Task<bool> HandleCriticalValueAsync(int criticalValueId, string doctor, string phone, string? note, int userId)
    {
        var criticalValue = await _context.CriticalValues.FindAsync(criticalValueId);
        if (criticalValue == null)
            return false;

        criticalValue.NotifiedTime = DateTime.UtcNow;
        criticalValue.NotifiedDoctor = doctor;
        criticalValue.NotifiedPhone = phone;
        criticalValue.NotificationNote = note;
        criticalValue.NotifiedBy = userId;
        criticalValue.Status = CriticalValueStatus.Notified;

        await _context.SaveChangesAsync();

        // 记录审计日志
        await _auditLogService.LogAsync(userId, "CriticalValue", "CriticalValue", criticalValueId,
            null, null, $"Critical value notified to {doctor}");

        return true;
    }

    private async Task CheckResultValue(TestResult result)
    {
        var project = await _context.Projects
            .Include(p => p.ReferenceRanges)
            .FirstOrDefaultAsync(p => p.Id == result.ProjectId);

        if (project == null) return;

        // 检查是否超出参考范围
        result.IsAbnormal = false;
        result.IsCritical = false;

        if (decimal.TryParse(result.ResultValue, out var numericValue))
        {
            // 检查危急值
            if (!string.IsNullOrEmpty(project.CriticalLow) && decimal.TryParse(project.CriticalLow, out var criticalLow))
            {
                if (numericValue < criticalLow)
                {
                    result.IsCritical = true;
                    result.IsAbnormal = true;
                    result.ResultType = "危急值-偏低";
                }
            }

            if (!string.IsNullOrEmpty(project.CriticalHigh) && decimal.TryParse(project.CriticalHigh, out var criticalHigh))
            {
                if (numericValue > criticalHigh)
                {
                    result.IsCritical = true;
                    result.IsAbnormal = true;
                    result.ResultType = "危急值-偏高";
                }
            }

            // 检查参考范围
            if (!result.IsCritical)
            {
                if (project.MinValue.HasValue && numericValue < project.MinValue.Value)
                {
                    result.IsAbnormal = true;
                    result.ResultType = "偏低";
                }
                else if (project.MaxValue.HasValue && numericValue > project.MaxValue.Value)
                {
                    result.IsAbnormal = true;
                    result.ResultType = "偏高";
                }
                else
                {
                    result.ResultType = "正常";
                }
            }
        }
    }
}

