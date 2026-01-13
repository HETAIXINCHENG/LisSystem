using Lis.Api.DTOs;
using Lis.Api.Models;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// 获取所有用户
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<List<User>>> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    /// <summary>
    /// 根据ID获取用户
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
            return NotFound();
        return Ok(user);
    }

    /// <summary>
    /// 创建用户
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<User>> CreateUser([FromBody] CreateUserDto dto)
    {
        var user = new User
        {
            Username = dto.Username,
            PasswordHash = dto.Password,
            RealName = dto.RealName,
            Phone = dto.Phone,
            Email = dto.Email,
            RoleId = dto.RoleId,
            IsActive = true
        };

        var createdUser = await _userService.CreateUserAsync(user);
        return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdUser);
    }

    /// <summary>
    /// 更新用户
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<ActionResult<User>> UpdateUser(int id, [FromBody] UpdateUserDto dto)
    {
        try
        {
            var user = new User
            {
                RealName = dto.RealName,
                Phone = dto.Phone,
                Email = dto.Email,
                RoleId = dto.RoleId,
                IsActive = dto.IsActive,
                PasswordHash = dto.Password ?? string.Empty
            };

            var updatedUser = await _userService.UpdateUserAsync(id, user);
            return Ok(updatedUser);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// 删除用户（软删除）
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var result = await _userService.DeleteUserAsync(id);
        if (!result)
            return NotFound();
        return NoContent();
    }

    /// <summary>
    /// 分配权限
    /// </summary>
    [HttpPost("{userId}/permissions/{permissionId}")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> AssignPermission(int userId, int permissionId)
    {
        var result = await _userService.AssignPermissionAsync(userId, permissionId);
        if (!result)
            return BadRequest(new { Message = "Permission already assigned or invalid" });
        return Ok(new { Message = "Permission assigned successfully" });
    }

    /// <summary>
    /// 移除权限
    /// </summary>
    [HttpDelete("{userId}/permissions/{permissionId}")]
    [Authorize(Roles = "检验医师")]
    public async Task<IActionResult> RemovePermission(int userId, int permissionId)
    {
        var result = await _userService.RemovePermissionAsync(userId, permissionId);
        if (!result)
            return NotFound();
        return NoContent();
    }
}

