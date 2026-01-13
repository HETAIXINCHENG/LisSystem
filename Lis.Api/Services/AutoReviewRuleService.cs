using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class AutoReviewRuleService : IAutoReviewRuleService
{
    private readonly LisDbContext _context;

    public AutoReviewRuleService(LisDbContext context)
    {
        _context = context;
    }

    public async Task<List<AutoReviewRule>> GetAllRulesAsync()
    {
        return await _context.AutoReviewRules
            .Include(ar => ar.Project)
            .Include(ar => ar.Creator)
            .AsNoTracking()
            .OrderByDescending(ar => ar.Priority)
            .ThenBy(ar => ar.Name)
            .ToListAsync();
    }

    public async Task<AutoReviewRule?> GetRuleByIdAsync(int id)
    {
        return await _context.AutoReviewRules
            .Include(ar => ar.Project)
            .Include(ar => ar.Creator)
            .AsNoTracking()
            .FirstOrDefaultAsync(ar => ar.Id == id);
    }

    public async Task<AutoReviewRule> CreateRuleAsync(AutoReviewRule rule)
    {
        rule.CreatedAt = DateTime.UtcNow;
        _context.AutoReviewRules.Add(rule);
        await _context.SaveChangesAsync();
        return rule;
    }

    public async Task<AutoReviewRule> UpdateRuleAsync(int id, AutoReviewRule rule)
    {
        var existing = await _context.AutoReviewRules.FindAsync(id);
        if (existing == null)
            throw new KeyNotFoundException("Auto review rule not found");

        existing.Name = rule.Name;
        existing.ProjectId = rule.ProjectId;
        existing.Category = rule.Category;
        existing.RuleType = rule.RuleType;
        existing.RuleExpression = rule.RuleExpression;
        existing.Action = rule.Action;
        existing.ReviewLevel = rule.ReviewLevel;
        existing.Priority = rule.Priority;
        existing.IsEnabled = rule.IsEnabled;
        existing.Description = rule.Description;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteRuleAsync(int id)
    {
        var rule = await _context.AutoReviewRules.FindAsync(id);
        if (rule == null)
            return false;

        _context.AutoReviewRules.Remove(rule);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleRuleAsync(int id, bool enabled)
    {
        var rule = await _context.AutoReviewRules.FindAsync(id);
        if (rule == null)
            return false;

        rule.IsEnabled = enabled;
        rule.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<AutoReviewRule>> GetRulesByProjectIdAsync(int projectId)
    {
        return await _context.AutoReviewRules
            .Where(ar => ar.IsEnabled && (ar.ProjectId == null || ar.ProjectId == projectId))
            .AsNoTracking()
            .OrderByDescending(ar => ar.Priority)
            .ToListAsync();
    }

    public async Task<string> EvaluateResultAsync(int resultId, string resultValue, int projectId)
    {
        var rules = await GetRulesByProjectIdAsync(projectId);
        
        foreach (var rule in rules)
        {
            // 这里应该实现规则评估逻辑
            // 简化处理，实际应该解析 RuleExpression 并评估
            if (rule.RuleType == "Range" && rule.Action == "AutoPass")
            {
                // 示例：范围检查
                return "AutoPass";
            }
        }

        return "RequireReview";
    }
}

