using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 检验申请单表
/// </summary>
[Table("TestRequests")]
public class TestRequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string RequestNo { get; set; } = string.Empty; // 申请单号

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
    public string? Department { get; set; } // 申请科室

    [MaxLength(50)]
    public string? BedNo { get; set; } // 床号

    [MaxLength(50)]
    public string? DoctorName { get; set; } // 申请医生

    [MaxLength(50)]
    public string? DoctorCode { get; set; } // 医生工号

    public int? SpecimenTypeId { get; set; } // 标本类型ID

    [ForeignKey("SpecimenTypeId")]
    public virtual SpecimenType? SpecimenType { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Pending; // 申请状态

    public DateTime? RequestTime { get; set; } // 申请时间

    public DateTime? CollectionTime { get; set; } // 要求采集时间

    [MaxLength(500)]
    public string? ClinicalDiagnosis { get; set; } // 临床诊断

    [MaxLength(500)]
    public string? ClinicalSymptoms { get; set; } // 临床症状

    [MaxLength(1000)]
    public string? Remark { get; set; } // 备注

    public int? RequestUserId { get; set; } // 申请人ID

    [ForeignKey("RequestUserId")]
    public virtual User? RequestUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // 导航属性
    public virtual ICollection<TestRequestProject> TestRequestProjects { get; set; } = new List<TestRequestProject>();
    public virtual ICollection<Sample> Samples { get; set; } = new List<Sample>();
}

/// <summary>
/// 申请单状态枚举
/// </summary>
public enum RequestStatus
{
    Pending = 0,        // 待处理
    Approved = 1,       // 已批准
    Collected = 2,      // 已采集
    Received = 3,       // 已接收
    Testing = 4,        // 检测中
    Completed = 5,      // 已完成
    Cancelled = 6       // 已取消
}

/// <summary>
/// 申请单项目关联表
/// </summary>
[Table("TestRequestProjects")]
public class TestRequestProject
{
    [Key]
    public int Id { get; set; }

    public int TestRequestId { get; set; }

    [ForeignKey("TestRequestId")]
    public virtual TestRequest TestRequest { get; set; } = null!;

    public int ProjectId { get; set; }

    [ForeignKey("ProjectId")]
    public virtual Project Project { get; set; } = null!;

    public bool IsUrgent { get; set; } = false; // 是否加急

    [MaxLength(500)]
    public string? Remark { get; set; } // 项目备注
}

