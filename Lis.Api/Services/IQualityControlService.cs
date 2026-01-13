using Lis.Api.Models;

namespace Lis.Api.Services;

public interface IQualityControlService
{
    Task<List<QualityControlData>> GetAllQCDataAsync();
    Task<List<QualityControlData>> GetQCDataAsync(int projectId, DateTime? startDate, DateTime? endDate);
    Task<QualityControlData> AddQCDataAsync(QualityControlData qcData);
    Task<bool> EvaluateQCAsync(int qcDataId);
    Task<List<QualityControlRule>> GetQCRulesAsync(int projectId);
    Task<QualityControlRule> AddQCRuleAsync(QualityControlRule rule);
}

