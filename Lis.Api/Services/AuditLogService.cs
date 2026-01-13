using System.Text.Json;
using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class AuditLogService : IAuditLogService
{
    private readonly LisDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditLogService(LisDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogAsync(int userId, string action, string entityType, int? entityId, string? oldValue, string? newValue, string? description)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        var ipAddress = httpContext?.Connection.RemoteIpAddress?.ToString();
        var userAgent = httpContext?.Request.Headers["User-Agent"].ToString();

        var auditLog = new AuditLog
        {
            UserId = userId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            OldValue = oldValue,
            NewValue = newValue,
            Description = description,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            CreatedAt = DateTime.UtcNow
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }

    public async Task<List<AuditLog>> GetAuditLogsAsync(DateTime? startDate, DateTime? endDate, int? userId, string? entityType)
    {
        var query = _context.AuditLogs
            .Include(al => al.User)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(al => al.CreatedAt >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(al => al.CreatedAt <= endDate.Value);

        if (userId.HasValue)
            query = query.Where(al => al.UserId == userId);

        if (!string.IsNullOrEmpty(entityType))
            query = query.Where(al => al.EntityType == entityType);

        return await query
            .OrderByDescending(al => al.CreatedAt)
            .ToListAsync();
    }
}

