using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 样本表
/// </summary>
[Table("Samples")]
public class Sample
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Barcode { get; set; } = string.Empty; // 条形码/二维码

    [MaxLength(50)]
    public string? PatientId { get; set; } // 患者ID

    [MaxLength(100)]
    public string? PatientName { get; set; }

    [MaxLength(10)]
    public string? Gender { get; set; }

    public DateTime? BirthDate { get; set; }

    [MaxLength(20)]
    public string? Age { get; set; }

    [MaxLength(50)]
    public string? Department { get; set; } // 科室

    [MaxLength(50)]
    public string? BedNo { get; set; } // 床号

    [MaxLength(50)]
    public string? ApplicationNo { get; set; } // 申请单号

    public int? TestRequestId { get; set; } // 申请单ID

    [ForeignKey("TestRequestId")]
    public virtual TestRequest? TestRequest { get; set; }

    public int? SpecimenTypeId { get; set; } // 标本类型ID

    [ForeignKey("SpecimenTypeId")]
    public virtual SpecimenType? SpecimenType { get; set; }

    public DateTime? CollectionTime { get; set; } // 采样时间

    public DateTime? ReceiveTime { get; set; } // 接收时间

    public SampleStatus Status { get; set; } = SampleStatus.PendingCollection;

    [MaxLength(500)]
    public string? AbnormalNote { get; set; } // 异常标记：溶血、脂血、量不足、标签脱落等

    public int? CollectorId { get; set; } // 采样员ID

    [ForeignKey("CollectorId")]
    public virtual User? Collector { get; set; }

    public int? ReceiverId { get; set; } // 接收员ID

    [ForeignKey("ReceiverId")]
    public virtual User? Receiver { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // 导航属性
    public virtual ICollection<SampleProject> SampleProjects { get; set; } = new List<SampleProject>();
    public virtual ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
}

/// <summary>
/// 样本状态枚举
/// </summary>
public enum SampleStatus
{
    PendingCollection = 0,  // 待采集
    Collected = 1,          // 已采集
    InTransit = 2,          // 运输中
    Received = 3,           // 已接收
    Testing = 4,            // 检测中
    Completed = 5,          // 完成
    Reported = 6            // 已报告
}

