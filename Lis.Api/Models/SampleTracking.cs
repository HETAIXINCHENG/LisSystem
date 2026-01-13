using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 标本流转跟踪表
/// </summary>
[Table("SampleTrackings")]
public class SampleTracking
{
    [Key]
    public int Id { get; set; }

    public int SampleId { get; set; }

    [ForeignKey("SampleId")]
    public virtual Sample Sample { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = string.Empty; // 操作：采集、接收、检测、审核、发布等

    [MaxLength(50)]
    public string? FromStatus { get; set; } // 原状态

    [MaxLength(50)]
    public string? ToStatus { get; set; } // 新状态

    [MaxLength(200)]
    public string? Location { get; set; } // 位置：采样点、检验科、仪器等

    public int? OperatorId { get; set; } // 操作人ID

    [ForeignKey("OperatorId")]
    public virtual User? Operator { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; } // 备注

    public DateTime ActionTime { get; set; } = DateTime.UtcNow; // 操作时间

    [MaxLength(50)]
    public string? IpAddress { get; set; } // 操作IP地址

    [MaxLength(200)]
    public string? DeviceInfo { get; set; } // 设备信息
}

