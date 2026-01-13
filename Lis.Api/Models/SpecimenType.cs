using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 标本类型表
/// </summary>
[Table("SpecimenTypes")]
public class SpecimenType
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty; // 标本类型编码

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty; // 标本类型名称（如：全血、血清、血浆、尿液、粪便等）

    [MaxLength(200)]
    public string? Description { get; set; } // 描述

    [MaxLength(50)]
    public string? Category { get; set; } // 类别：血液、体液、组织等

    public int? StorageTemperature { get; set; } // 保存温度（摄氏度）

    public int? StorageHours { get; set; } // 保存时间（小时）

    [MaxLength(500)]
    public string? CollectionInstructions { get; set; } // 采集说明

    [MaxLength(500)]
    public string? StorageInstructions { get; set; } // 保存说明

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // 导航属性
    public virtual ICollection<TestRequest> TestRequests { get; set; } = new List<TestRequest>();
    public virtual ICollection<Sample> Samples { get; set; } = new List<Sample>();
}

