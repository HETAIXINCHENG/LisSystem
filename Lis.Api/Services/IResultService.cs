using Lis.Api.Models;

namespace Lis.Api.Services;

public interface IResultService
{
    Task<List<TestResult>> GetAllResultsAsync();
    Task<List<TestResult>> GetResultsBySampleIdAsync(int sampleId);
    Task<TestResult?> GetResultByIdAsync(int id);
    Task<TestResult> CreateResultAsync(TestResult result);
    Task<TestResult> UpdateResultAsync(int id, TestResult result, int userId, string? reason);
    Task<bool> ReviewResultAsync(int id, int reviewerId, ReviewLevel level);
    Task<bool> ReportResultAsync(int id);
    Task<List<CriticalValue>> GetCriticalValuesAsync();
    Task<bool> HandleCriticalValueAsync(int criticalValueId, string doctor, string phone, string? note, int userId);
}

public enum ReviewLevel
{
    First = 1,
    Second = 2,
    Final = 3
}

