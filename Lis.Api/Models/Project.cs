using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 检验项目表
/// </summary>
[Table("Projects")]
public class Project
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty; // 项目编码

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty; // 项目名称

    [MaxLength(50)]
    public string? Unit { get; set; } // 单位

    [MaxLength(20)]
    public string? DataType { get; set; } // 数据类型：数值、文本、枚举等

    [MaxLength(50)]
    public string? Category { get; set; } // 类别：生化、免疫、微生物、血常规等

    public decimal? MinValue { get; set; } // 最小值

    public decimal? MaxValue { get; set; } // 最大值

    [MaxLength(100)]
    public string? CriticalLow { get; set; } // 危急值下限

    [MaxLength(100)]
    public string? CriticalHigh { get; set; } // 危急值上限

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public virtual ICollection<ProjectReferenceRange> ReferenceRanges { get; set; } = new List<ProjectReferenceRange>();
    public virtual ICollection<ProjectPackage> ProjectPackages { get; set; } = new List<ProjectPackage>();
    public virtual ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
    public virtual ICollection<QualityControlData> QualityControlData { get; set; } = new List<QualityControlData>();
}

