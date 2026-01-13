using Lis.Api.Models;

namespace Lis.Api.Services;

public interface IAuditLogService
{
    Task LogAsync(int userId, string action, string entityType, int? entityId, string? oldValue, string? newValue, string? description);
    Task<List<AuditLog>> GetAuditLogsAsync(DateTime? startDate, DateTime? endDate, int? userId, string? entityType);
}

