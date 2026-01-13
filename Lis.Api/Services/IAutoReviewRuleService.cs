using Lis.Api.Models;

namespace Lis.Api.Services;

public interface IAutoReviewRuleService
{
    Task<List<AutoReviewRule>> GetAllRulesAsync();
    Task<AutoReviewRule?> GetRuleByIdAsync(int id);
    Task<AutoReviewRule> CreateRuleAsync(AutoReviewRule rule);
    Task<AutoReviewRule> UpdateRuleAsync(int id, AutoReviewRule rule);
    Task<bool> DeleteRuleAsync(int id);
    Task<bool> ToggleRuleAsync(int id, bool enabled);
    Task<List<AutoReviewRule>> GetRulesByProjectIdAsync(int projectId);
    Task<string> EvaluateResultAsync(int resultId, string resultValue, int projectId);
}

