using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 检验套餐表（如"术前八项"）
/// </summary>
[Table("ProjectPackages")]
public class ProjectPackage
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Department { get; set; } // 适用科室

    [MaxLength(50)]
    public string? DiseaseType { get; set; } // 适用病种

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public virtual ICollection<PackageProject> PackageProjects { get; set; } = new List<PackageProject>();
}

