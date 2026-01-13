using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 试剂使用记录表
/// </summary>
[Table("ReagentUsages")]
public class ReagentUsage
{
    [Key]
    public int Id { get; set; }

    public int ReagentId { get; set; }

    [ForeignKey("ReagentId")]
    public virtual Reagent Reagent { get; set; } = null!;

    public int? ResultId { get; set; } // 关联的检验结果

    [ForeignKey("ResultId")]
    public virtual TestResult? Result { get; set; }

    public decimal Quantity { get; set; } // 使用量

    public DateTime UsedAt { get; set; } = DateTime.UtcNow;

    public int UsedBy { get; set; } // 使用人ID

    [ForeignKey("UsedBy")]
    public virtual User UsedByUser { get; set; } = null!;
}

