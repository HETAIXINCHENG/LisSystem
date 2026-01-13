using Lis.Api.Models;

namespace Lis.Api.Services;

public interface IReportService
{
    Task<List<Report>> GetAllReportsAsync();
    Task<Report?> GetReportByIdAsync(int id);
    Task<Report?> GetReportBySampleIdAsync(int sampleId);
    Task<Report> GenerateReportAsync(int sampleId, string reportType);
    Task<bool> PublishReportAsync(int id);
    Task<bool> PrintReportAsync(int id, string location);
}

