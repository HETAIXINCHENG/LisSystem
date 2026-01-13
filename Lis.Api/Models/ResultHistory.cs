using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 结果修正历史表（结果修正留痕，旧值保留，不可覆盖）
/// </summary>
[Table("ResultHistories")]
public class ResultHistory
{
    [Key]
    public int Id { get; set; }

    public int ResultId { get; set; }

    [ForeignKey("ResultId")]
    public virtual TestResult Result { get; set; } = null!;

    [MaxLength(200)]
    public string? OldValue { get; set; } // 旧值

    [MaxLength(200)]
    public string? NewValue { get; set; } // 新值

    [MaxLength(500)]
    public string? Reason { get; set; } // 修正原因

    public int ModifiedBy { get; set; } // 修改人ID

    [ForeignKey("ModifiedBy")]
    public virtual User ModifiedByUser { get; set; } = null!;

    public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string? ElectronicSignature { get; set; } // 电子签名（符合《电子病历规范》）
}

