using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 报告结果关联表
/// </summary>
[Table("ReportResults")]
public class ReportResult
{
    [Key]
    public int Id { get; set; }

    public int ReportId { get; set; }

    [ForeignKey("ReportId")]
    public virtual Report Report { get; set; } = null!;

    public int ResultId { get; set; }

    [ForeignKey("ResultId")]
    public virtual TestResult Result { get; set; } = null!;
}

