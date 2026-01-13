using Lis.Api.Models;

namespace Lis.Api.Services;

public interface IAuthService
{
    Task<string> LoginAsync(string username, string password);
    Task<bool> RegisterAsync(string username, string password, string realName, int roleId);
    Task<User?> GetUserByUsernameAsync(string username);
}

