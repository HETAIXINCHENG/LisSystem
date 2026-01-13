using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 试剂项目关联表（与检验项目绑定，自动扣减用量）
/// </summary>
[Table("ReagentProjects")]
public class ReagentProject
{
    [Key]
    public int Id { get; set; }

    public int ReagentId { get; set; }

    [ForeignKey("ReagentId")]
    public virtual Reagent Reagent { get; set; } = null!;

    public int ProjectId { get; set; }

    [ForeignKey("ProjectId")]
    public virtual Project Project { get; set; } = null!;

    public decimal UsagePerTest { get; set; } = 1; // 每次检测用量
}

