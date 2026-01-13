using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 权限表（细粒度权限控制）
/// </summary>
[Table("Permissions")]
public class Permission
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty; // 如：审核生化项目、审核免疫项目

    [MaxLength(50)]
    public string? Resource { get; set; } // 资源类型：Project, Sample, Result等

    [MaxLength(200)]
    public string? Description { get; set; }

    // 导航属性
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    public virtual ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
}

