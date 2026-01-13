using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 自动审核规则表
/// </summary>
[Table("AutoReviewRules")]
public class AutoReviewRule
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty; // 规则名称

    public int? ProjectId { get; set; } // 项目ID（null表示适用于所有项目）

    [ForeignKey("ProjectId")]
    public virtual Project? Project { get; set; }

    [MaxLength(50)]
    public string? Category { get; set; } // 规则类别：数值范围、危急值、Delta检查等

    [MaxLength(20)]
    public string RuleType { get; set; } = string.Empty; // 规则类型：Range、Critical、Delta、DeltaPercent等

    [MaxLength(1000)]
    public string RuleExpression { get; set; } = string.Empty; // 规则表达式（JSON格式）

    [MaxLength(20)]
    public string Action { get; set; } = string.Empty; // 动作：AutoPass、AutoReject、RequireReview等

    public int? ReviewLevel { get; set; } // 审核级别：1-初审，2-复审，3-终审

    public int Priority { get; set; } = 0; // 优先级（数字越大优先级越高）

    public bool IsEnabled { get; set; } = true; // 是否启用

    [MaxLength(500)]
    public string? Description { get; set; } // 规则描述

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; } // 创建人ID

    [ForeignKey("CreatedBy")]
    public virtual User? Creator { get; set; }
}

