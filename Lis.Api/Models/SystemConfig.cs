using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 系统配置表
/// </summary>
[Table("SystemConfigs")]
public class SystemConfig
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string ConfigKey { get; set; } = string.Empty; // 配置键

    [MaxLength(50)]
    public string? Category { get; set; } // 配置类别：系统、业务、界面等

    [Column(TypeName = "text")]
    public string? ConfigValue { get; set; } // 配置值

    [MaxLength(200)]
    public string? Description { get; set; } // 配置描述

    [MaxLength(50)]
    public string? ValueType { get; set; } = "String"; // 值类型：String、Int、Bool、Json等

    public bool IsSystem { get; set; } = false; // 是否系统配置（系统配置不允许删除）

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; } // 更新人ID

    [ForeignKey("UpdatedBy")]
    public virtual User? Updater { get; set; }
}

