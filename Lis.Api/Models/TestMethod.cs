using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 检验方法表
/// </summary>
[Table("TestMethods")]
public class TestMethod
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty; // 方法编码

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty; // 方法名称（如：酶法、免疫比浊法、PCR等）

    [MaxLength(200)]
    public string? Description { get; set; } // 描述

    [MaxLength(50)]
    public string? Category { get; set; } // 类别：生化、免疫、分子等

    [MaxLength(100)]
    public string? Principle { get; set; } // 原理

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // 导航属性
    public virtual ICollection<ProjectMethod> ProjectMethods { get; set; } = new List<ProjectMethod>();
}

/// <summary>
/// 项目方法关联表
/// </summary>
[Table("ProjectMethods")]
public class ProjectMethod
{
    [Key]
    public int Id { get; set; }

    public int ProjectId { get; set; }

    [ForeignKey("ProjectId")]
    public virtual Project Project { get; set; } = null!;

    public int TestMethodId { get; set; }

    [ForeignKey("TestMethodId")]
    public virtual TestMethod TestMethod { get; set; } = null!;

    public bool IsDefault { get; set; } = false; // 是否默认方法

    public int? Priority { get; set; } // 优先级
}

