using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 质控数据表
/// </summary>
[Table("QualityControlData")]
public class QualityControlData
{
    [Key]
    public int Id { get; set; }

    public int ProjectId { get; set; }

    [ForeignKey("ProjectId")]
    public virtual Project Project { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string ControlLevel { get; set; } = string.Empty; // 质控水平：Level1, Level2, Level3

    [MaxLength(50)]
    public string? ControlLot { get; set; } // 质控品批号

    public decimal ResultValue { get; set; } // 质控结果值

    public DateTime TestDate { get; set; } = DateTime.UtcNow; // 检测日期

    [MaxLength(50)]
    public string? InstrumentId { get; set; } // 仪器ID

    public int TesterId { get; set; } // 检测员ID

    [ForeignKey("TesterId")]
    public virtual User Tester { get; set; } = null!;

    public QCStatus Status { get; set; } = QCStatus.Pending; // 质控状态

    [MaxLength(500)]
    public string? RuleViolation { get; set; } // Westgard规则违反：1₂s、1₃s、2₂s等

    public bool IsInControl { get; set; } = true; // 是否在控

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// 质控状态枚举
/// </summary>
public enum QCStatus
{
    Pending = 0,    // 待审核
    InControl = 1,  // 在控
    OutOfControl = 2, // 失控
    Rejected = 3    // 已拒绝
}

