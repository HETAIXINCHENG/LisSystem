using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 仪器维护记录表
/// </summary>
[Table("InstrumentMaintenances")]
public class InstrumentMaintenance
{
    [Key]
    public int Id { get; set; }

    public int InstrumentId { get; set; }

    [ForeignKey("InstrumentId")]
    public virtual Instrument Instrument { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string MaintenanceType { get; set; } = string.Empty; // 维护类型：日常保养、定期维护、故障维修、校准等

    [MaxLength(200)]
    public string? Title { get; set; } // 维护标题

    [Column(TypeName = "text")]
    public string? Description { get; set; } // 维护描述

    public DateTime MaintenanceDate { get; set; } // 维护日期

    public DateTime? NextMaintenanceDate { get; set; } // 下次维护日期

    [MaxLength(50)]
    public string? MaintenancePerson { get; set; } // 维护人员

    public int? MaintenanceUserId { get; set; } // 维护人员ID

    [ForeignKey("MaintenanceUserId")]
    public virtual User? MaintenanceUser { get; set; }

    [MaxLength(50)]
    public string? Vendor { get; set; } // 维护厂商

    [MaxLength(20)]
    public string? Cost { get; set; } // 维护费用

    public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Planned; // 维护状态

    [MaxLength(1000)]
    public string? Notes { get; set; } // 备注

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// 维护状态枚举
/// </summary>
public enum MaintenanceStatus
{
    Planned = 0,        // 计划中
    InProgress = 1,     // 进行中
    Completed = 2,      // 已完成
    Cancelled = 3       // 已取消
}

