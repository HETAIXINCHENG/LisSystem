using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 套餐项目关联表
/// </summary>
[Table("PackageProjects")]
public class PackageProject
{
    [Key]
    public int Id { get; set; }

    public int PackageId { get; set; }

    [ForeignKey("PackageId")]
    public virtual ProjectPackage Package { get; set; } = null!;

    public int ProjectId { get; set; }

    [ForeignKey("ProjectId")]
    public virtual Project Project { get; set; } = null!;

    public int SortOrder { get; set; } // 排序
}

