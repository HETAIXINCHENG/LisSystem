using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 项目参考范围表（支持按性别、年龄、孕周动态匹配）
/// </summary>
[Table("ProjectReferenceRanges")]
public class ProjectReferenceRange
{
    [Key]
    public int Id { get; set; }

    public int ProjectId { get; set; }

    [ForeignKey("ProjectId")]
    public virtual Project Project { get; set; } = null!;

    [MaxLength(10)]
    public string? Gender { get; set; } // 性别：M/F/ALL

    public int? MinAge { get; set; } // 最小年龄（月）

    public int? MaxAge { get; set; } // 最大年龄（月）

    public int? MinPregnancyWeek { get; set; } // 最小孕周

    public int? MaxPregnancyWeek { get; set; } // 最大孕周

    [MaxLength(100)]
    public string? ReferenceLow { get; set; } // 参考值下限

    [MaxLength(100)]
    public string? ReferenceHigh { get; set; } // 参考值上限

    [MaxLength(200)]
    public string? Description { get; set; } // 如：儿童、成人、孕早期等
}

