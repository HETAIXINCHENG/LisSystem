using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 样本项目关联表
/// </summary>
[Table("SampleProjects")]
public class SampleProject
{
    [Key]
    public int Id { get; set; }

    public int SampleId { get; set; }

    [ForeignKey("SampleId")]
    public virtual Sample Sample { get; set; } = null!;

    public int ProjectId { get; set; }

    [ForeignKey("ProjectId")]
    public virtual Project Project { get; set; } = null!;

    public int? PackageId { get; set; } // 如果来自套餐

    [ForeignKey("PackageId")]
    public virtual ProjectPackage? Package { get; set; }
}

