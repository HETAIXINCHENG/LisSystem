using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class UserService : IUserService
{
    private readonly LisDbContext _context;
    private readonly IEncryptionService _encryptionService;

    public UserService(LisDbContext context, IEncryptionService encryptionService)
    {
        _context = context;
        _encryptionService = encryptionService;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _context.Users
            .Include(u => u.Role)
            .AsNoTracking() // 使用 AsNoTracking 提高性能并避免循环引用问题
            .ToListAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _context.Users
            .Include(u => u.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        if (!string.IsNullOrEmpty(user.PasswordHash))
        {
            user.PasswordHash = _encryptionService.HashPassword(user.PasswordHash);
        }

        user.CreatedAt = DateTime.UtcNow;
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateUserAsync(int id, User user)
    {
        var existingUser = await _context.Users.FindAsync(id);
        if (existingUser == null)
            throw new KeyNotFoundException("User not found");

        existingUser.RealName = user.RealName;
        existingUser.Phone = user.Phone;
        existingUser.Email = user.Email;
        existingUser.RoleId = user.RoleId;
        existingUser.IsActive = user.IsActive;
        existingUser.UpdatedAt = DateTime.UtcNow;

        if (!string.IsNullOrEmpty(user.PasswordHash))
        {
            existingUser.PasswordHash = _encryptionService.HashPassword(user.PasswordHash);
        }

        await _context.SaveChangesAsync();
        return existingUser;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return false;

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignPermissionAsync(int userId, int permissionId)
    {
        if (await _context.UserPermissions.AnyAsync(up => up.UserId == userId && up.PermissionId == permissionId))
        {
            return false;
        }

        var userPermission = new UserPermission
        {
            UserId = userId,
            PermissionId = permissionId
        };

        _context.UserPermissions.Add(userPermission);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemovePermissionAsync(int userId, int permissionId)
    {
        var userPermission = await _context.UserPermissions
            .FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == permissionId);

        if (userPermission == null)
            return false;

        _context.UserPermissions.Remove(userPermission);
        await _context.SaveChangesAsync();
        return true;
    }
}

