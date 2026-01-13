using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 报告模板表
/// </summary>
[Table("ReportTemplates")]
public class ReportTemplate
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty; // 模板名称

    [MaxLength(50)]
    public string? Code { get; set; } // 模板编码

    [MaxLength(50)]
    public string TemplateType { get; set; } = string.Empty; // 模板类型：PDF、HTML、Word等

    [MaxLength(50)]
    public string? Category { get; set; } // 类别：常规报告、微生物报告、病理报告等

    [Column(TypeName = "text")]
    public string? TemplateContent { get; set; } // 模板内容（HTML/XML/JSON）

    [Column(TypeName = "text")]
    public string? TemplateConfig { get; set; } // 模板配置（JSON格式，包含布局、字段绑定等）

    [MaxLength(500)]
    public string? TemplatePath { get; set; } // 模板文件路径

    [MaxLength(1000)]
    public string? Description { get; set; } // 模板描述

    public bool IsDefault { get; set; } = false; // 是否默认模板

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; } // 创建人ID

    [ForeignKey("CreatedBy")]
    public virtual User? Creator { get; set; }

    // 导航属性
    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();
}

