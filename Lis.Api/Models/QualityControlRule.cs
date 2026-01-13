using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 质控规则配置表（Westgard多规则）
/// </summary>
[Table("QualityControlRules")]
public class QualityControlRule
{
    [Key]
    public int Id { get; set; }

    public int ProjectId { get; set; }

    [ForeignKey("ProjectId")]
    public virtual Project Project { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string RuleName { get; set; } = string.Empty; // 规则名称：1₂s、1₃s、2₂s、R₄s等

    [MaxLength(200)]
    public string? Description { get; set; } // 规则描述

    public decimal? Mean { get; set; } // 均值

    public decimal? SD { get; set; } // 标准差

    public decimal? CV { get; set; } // 变异系数

    public bool IsEnabled { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

