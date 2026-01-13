using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 操作日志审计表（谁在何时修改了什么结果）
/// </summary>
[Table("AuditLogs")]
public class AuditLog
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; } // 操作用户ID

    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = string.Empty; // 操作类型：Create, Update, Delete, Review, Report等

    [MaxLength(50)]
    public string? EntityType { get; set; } // 实体类型：Sample, Result, Report等

    public int? EntityId { get; set; } // 实体ID

    [MaxLength(500)]
    public string? OldValue { get; set; } // 旧值（JSON格式）

    [MaxLength(500)]
    public string? NewValue { get; set; } // 新值（JSON格式）

    [MaxLength(500)]
    public string? Description { get; set; } // 操作描述

    [MaxLength(50)]
    public string? IpAddress { get; set; } // IP地址

    [MaxLength(500)]
    public string? UserAgent { get; set; } // 用户代理

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

