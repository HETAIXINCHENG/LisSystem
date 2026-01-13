using System.ComponentModel.DataAnnotations;

namespace Lis.Api.DTOs;

public class LoginDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class RegisterDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string RealName { get; set; } = string.Empty;

    [Required]
    public int RoleId { get; set; }
}

