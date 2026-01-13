using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 仪器项目关联表
/// </summary>
[Table("InstrumentProjects")]
public class InstrumentProject
{
    [Key]
    public int Id { get; set; }

    public int InstrumentId { get; set; }

    [ForeignKey("InstrumentId")]
    public virtual Instrument Instrument { get; set; } = null!;

    public int ProjectId { get; set; }

    [ForeignKey("ProjectId")]
    public virtual Project Project { get; set; } = null!;

    [MaxLength(50)]
    public string? InstrumentProjectCode { get; set; } // 仪器端项目编码
}

