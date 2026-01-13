using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lis.Api.Models;

/// <summary>
/// 仪器设备表
/// </summary>
[Table("Instruments")]
public class Instrument
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty; // 仪器编码

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty; // 仪器名称

    [MaxLength(50)]
    public string? Manufacturer { get; set; } // 生产厂家

    [MaxLength(50)]
    public string? Model { get; set; } // 型号

    [MaxLength(20)]
    public string? Protocol { get; set; } // 通信协议：HL7、ASTM、TCP/IP等

    [MaxLength(100)]
    public string? ConnectionString { get; set; } // 连接字符串

    [MaxLength(50)]
    public string? IpAddress { get; set; } // IP地址

    public int? Port { get; set; } // 端口

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public virtual ICollection<InstrumentProject> InstrumentProjects { get; set; } = new List<InstrumentProject>();
}

