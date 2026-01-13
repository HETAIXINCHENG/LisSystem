using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 检验结果表
/// </summary>
[Table("TestResults")]
public class TestResult
{
    [Key]
    public int Id { get; set; }

    public int SampleId { get; set; }

    [ForeignKey("SampleId")]
    public virtual Sample Sample { get; set; } = null!;

    public int ProjectId { get; set; }

    [ForeignKey("ProjectId")]
    public virtual Project Project { get; set; } = null!;

    [MaxLength(200)]
    public string? ResultValue { get; set; } // 结果值

    [MaxLength(50)]
    public string? Unit { get; set; } // 单位

    [MaxLength(20)]
    public string? ResultType { get; set; } // 结果类型：正常、偏高、偏低、危急值

    public bool IsAbnormal { get; set; } // 是否异常

    public bool IsCritical { get; set; } // 是否危急值

    [MaxLength(500)]
    public string? Note { get; set; } // 备注

    public ResultStatus Status { get; set; } = ResultStatus.Pending; // 状态

    public int? FirstReviewerId { get; set; } // 初审员ID

    [ForeignKey("FirstReviewerId")]
    public virtual User? FirstReviewer { get; set; }

    public DateTime? FirstReviewTime { get; set; } // 初审时间

    public int? SecondReviewerId { get; set; } // 复审员ID

    [ForeignKey("SecondReviewerId")]
    public virtual User? SecondReviewer { get; set; }

    public DateTime? SecondReviewTime { get; set; } // 复审时间

    public int? FinalReviewerId { get; set; } // 终审员ID

    [ForeignKey("FinalReviewerId")]
    public virtual User? FinalReviewer { get; set; }

    public DateTime? FinalReviewTime { get; set; } // 终审时间

    public DateTime? ReportTime { get; set; } // 报告时间

    [MaxLength(50)]
    public string? InstrumentId { get; set; } // 仪器ID

    [MaxLength(50)]
    public string? InstrumentName { get; set; } // 仪器名称

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // 导航属性 - 结果修正历史
    public virtual ICollection<ResultHistory> ResultHistories { get; set; } = new List<ResultHistory>();
}

/// <summary>
/// 结果状态枚举
/// </summary>
public enum ResultStatus
{
    Pending = 0,        // 待检测
    Testing = 1,        // 检测中
    PendingReview = 2,  // 待审核
    FirstReviewed = 3,  // 已初审
    SecondReviewed = 4, // 已复审
    FinalReviewed = 5,  // 已终审
    Reported = 6,       // 已报告
    Rejected = 7        // 已拒绝
}

