using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 危急值处理记录表
/// </summary>
[Table("CriticalValues")]
public class CriticalValue
{
    [Key]
    public int Id { get; set; }

    public int ResultId { get; set; }

    [ForeignKey("ResultId")]
    public virtual TestResult Result { get; set; } = null!;

    [MaxLength(200)]
    public string? CriticalValueText { get; set; } // 危急值内容

    public DateTime DetectedTime { get; set; } = DateTime.UtcNow; // 检测到时间

    public DateTime? NotifiedTime { get; set; } // 通知医生时间

    [MaxLength(50)]
    public string? NotifiedDoctor { get; set; } // 通知的医生

    [MaxLength(20)]
    public string? NotifiedPhone { get; set; } // 通知电话

    [MaxLength(500)]
    public string? NotificationNote { get; set; } // 通知记录

    public int NotifiedBy { get; set; } // 通知人ID

    [ForeignKey("NotifiedBy")]
    public virtual User NotifiedByUser { get; set; } = null!;

    public CriticalValueStatus Status { get; set; } = CriticalValueStatus.Pending; // 处理状态
}

/// <summary>
/// 危急值状态枚举
/// </summary>
public enum CriticalValueStatus
{
    Pending = 0,    // 待处理
    Notified = 1,   // 已通知
    Confirmed = 2,  // 已确认
    Ignored = 3     // 已忽略
}

