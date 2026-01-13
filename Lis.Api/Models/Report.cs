using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 检验报告表
/// </summary>
[Table("Reports")]
public class Report
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string ReportNo { get; set; } = string.Empty; // 报告单号

    public int SampleId { get; set; }

    [ForeignKey("SampleId")]
    public virtual Sample Sample { get; set; } = null!;

    [MaxLength(20)]
    public string? ReportType { get; set; } // 报告类型：PDF、HTML、打印

    public int? TemplateId { get; set; } // 报告模板ID

    [ForeignKey("TemplateId")]
    public virtual ReportTemplate? Template { get; set; }

    [MaxLength(500)]
    public string? TemplatePath { get; set; } // 模板路径

    [Column(TypeName = "text")]
    public string? ReportContent { get; set; } // 报告内容（HTML/JSON）

    [MaxLength(500)]
    public string? ImagePath { get; set; } // 图文报告路径（如微生物药敏图、电泳图）

    public ReportStatus Status { get; set; } = ReportStatus.Draft;

    public int? ReporterId { get; set; } // 报告员ID

    [ForeignKey("ReporterId")]
    public virtual User? Reporter { get; set; }

    public DateTime? ReportTime { get; set; } // 报告时间

    public DateTime? PrintTime { get; set; } // 打印时间

    [MaxLength(50)]
    public string? PrintLocation { get; set; } // 打印位置：HIS、自助机、微信等

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public virtual ICollection<ReportResult> ReportResults { get; set; } = new List<ReportResult>();
}

/// <summary>
/// 报告状态枚举
/// </summary>
public enum ReportStatus
{
    Draft = 0,      // 草稿
    Generated = 1,  // 已生成
    Published = 2, // 已发布
    Printed = 3,   // 已打印
    Archived = 4   // 已归档
}

