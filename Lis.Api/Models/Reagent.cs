using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 试剂表
/// </summary>
[Table("Reagents")]
public class Reagent
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty; // 试剂编码

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty; // 试剂名称

    [MaxLength(50)]
    public string? Manufacturer { get; set; } // 生产厂家

    [MaxLength(50)]
    public string? LotNumber { get; set; } // 批号

    public DateTime? ProductionDate { get; set; } // 生产日期

    public DateTime? ExpiryDate { get; set; } // 有效期

    public DateTime? OpenDate { get; set; } // 开瓶日期

    public int? OpenExpiryDays { get; set; } // 开瓶后有效期（天数）

    public decimal? Quantity { get; set; } // 库存数量

    [MaxLength(50)]
    public string? Unit { get; set; } // 单位

    public decimal? MinStock { get; set; } // 最小库存预警值

    public ReagentStatus Status { get; set; } = ReagentStatus.Normal;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // 导航属性
    public virtual ICollection<ReagentProject> ReagentProjects { get; set; } = new List<ReagentProject>();
    public virtual ICollection<ReagentUsage> ReagentUsages { get; set; } = new List<ReagentUsage>();
}

/// <summary>
/// 试剂状态枚举
/// </summary>
public enum ReagentStatus
{
    Normal = 0,         // 正常
    LowStock = 1,       // 库存不足
    Expired = 2,        // 已过期
    NearExpiry = 3,     // 近效期
    OpenedExpired = 4   // 开瓶已过期
}

