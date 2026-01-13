using Lis.Api.Models;

namespace Lis.Api.Services;

public interface IUserService
{
    Task<List<User>> GetAllUsersAsync();
    Task<User?> GetUserByIdAsync(int id);
    Task<User> CreateUserAsync(User user);
    Task<User> UpdateUserAsync(int id, User user);
    Task<bool> DeleteUserAsync(int id);
    Task<bool> AssignPermissionAsync(int userId, int permissionId);
    Task<bool> RemovePermissionAsync(int userId, int permissionId);
}

