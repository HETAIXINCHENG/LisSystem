using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class QualityControlService : IQualityControlService
{
    private readonly LisDbContext _context;

    public QualityControlService(LisDbContext context)
    {
        _context = context;
    }

    public async Task<List<QualityControlData>> GetAllQCDataAsync()
    {
        return await _context.QualityControlData
            .Include(qc => qc.Project)
            .Include(qc => qc.Tester)
            .AsNoTracking()
            .OrderByDescending(qc => qc.TestDate)
            .ToListAsync();
    }

    public async Task<List<QualityControlData>> GetQCDataAsync(int projectId, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.QualityControlData
            .Include(qc => qc.Project)
            .Include(qc => qc.Tester)
            .Where(qc => qc.ProjectId == projectId);

        if (startDate.HasValue)
            query = query.Where(qc => qc.TestDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(qc => qc.TestDate <= endDate.Value);

        return await query.OrderByDescending(qc => qc.TestDate).AsNoTracking().ToListAsync();
    }

    public async Task<QualityControlData> AddQCDataAsync(QualityControlData qcData)
    {
        qcData.CreatedAt = DateTime.UtcNow;
        qcData.Status = QCStatus.Pending;

        _context.QualityControlData.Add(qcData);
        await _context.SaveChangesAsync();

        // 自动评估质控
        await EvaluateQCAsync(qcData.Id);

        return qcData;
    }

    public async Task<bool> EvaluateQCAsync(int qcDataId)
    {
        var qcData = await _context.QualityControlData
            .Include(qc => qc.Project)
            .FirstOrDefaultAsync(qc => qc.Id == qcDataId);

        if (qcData == null)
            return false;

        // 获取质控规则
        var rules = await _context.QualityControlRules
            .Where(r => r.ProjectId == qcData.ProjectId && r.IsEnabled)
            .ToListAsync();

        if (!rules.Any())
        {
            qcData.Status = QCStatus.InControl;
            qcData.IsInControl = true;
            await _context.SaveChangesAsync();
            return true;
        }

        // 获取最近30天的质控数据计算均值和标准差
        var recentQCData = await _context.QualityControlData
            .Where(qc => qc.ProjectId == qcData.ProjectId 
                && qc.ControlLevel == qcData.ControlLevel
                && qc.TestDate >= DateTime.UtcNow.AddDays(-30)
                && qc.Status == QCStatus.InControl)
            .Select(qc => qc.ResultValue)
            .ToListAsync();

        if (recentQCData.Count < 20)
        {
            // 数据不足，使用规则中的均值和标准差
            var rule = rules.FirstOrDefault();
            if (rule != null && rule.Mean.HasValue && rule.SD.HasValue)
            {
                recentQCData = new List<decimal> { rule.Mean.Value };
            }
        }

        var mean = recentQCData.Any() ? recentQCData.Average() : qcData.ResultValue;
        var sd = CalculateSD(recentQCData, mean);

        // Westgard多规则判断
        var violations = new List<string>();

        // 1₂s规则：超过2个标准差
        if (Math.Abs(qcData.ResultValue - mean) > 2 * sd)
        {
            violations.Add("1₂s");
        }

        // 1₃s规则：超过3个标准差
        if (Math.Abs(qcData.ResultValue - mean) > 3 * sd)
        {
            violations.Add("1₃s");
            qcData.IsInControl = false;
            qcData.Status = QCStatus.OutOfControl;
        }

        // 2₂s规则：连续2次超过2个标准差（同侧）
        var lastQC = await _context.QualityControlData
            .Where(qc => qc.ProjectId == qcData.ProjectId 
                && qc.ControlLevel == qcData.ControlLevel
                && qc.Id != qcData.Id
                && qc.TestDate < qcData.TestDate)
            .OrderByDescending(qc => qc.TestDate)
            .FirstOrDefaultAsync();

        if (lastQC != null)
        {
            var lastDeviation = lastQC.ResultValue - mean;
            var currentDeviation = qcData.ResultValue - mean;

            if (Math.Abs(lastDeviation) > 2 * sd && Math.Abs(currentDeviation) > 2 * sd
                && (lastDeviation > 0 && currentDeviation > 0 || lastDeviation < 0 && currentDeviation < 0))
            {
                violations.Add("2₂s");
                qcData.IsInControl = false;
                qcData.Status = QCStatus.OutOfControl;
            }
        }

        qcData.RuleViolation = violations.Any() ? string.Join(", ", violations) : null;

        if (qcData.Status == QCStatus.Pending)
        {
            qcData.Status = qcData.IsInControl ? QCStatus.InControl : QCStatus.OutOfControl;
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<QualityControlRule>> GetQCRulesAsync(int projectId)
    {
        return await _context.QualityControlRules
            .Where(r => r.ProjectId == projectId && r.IsEnabled)
            .ToListAsync();
    }

    public async Task<QualityControlRule> AddQCRuleAsync(QualityControlRule rule)
    {
        rule.CreatedAt = DateTime.UtcNow;
        _context.QualityControlRules.Add(rule);
        await _context.SaveChangesAsync();
        return rule;
    }

    private decimal CalculateSD(List<decimal> values, decimal mean)
    {
        if (values.Count < 2)
            return 0;

        var sumSquaredDiff = values.Sum(v => (v - mean) * (v - mean));
        return (decimal)Math.Sqrt((double)(sumSquaredDiff / values.Count));
    }
}

