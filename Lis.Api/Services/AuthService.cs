using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Lis.Api.Services;

public class AuthService : IAuthService
{
    private readonly LisDbContext _context;
    private readonly IEncryptionService _encryptionService;
    private readonly IConfiguration _configuration;

    public AuthService(LisDbContext context, IEncryptionService encryptionService, IConfiguration configuration)
    {
        _context = context;
        _encryptionService = encryptionService;
        _configuration = configuration;
    }

    public async Task<string> LoginAsync(string username, string password)
    {
        // 先查找用户（不检查 IsActive）
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid username or password");
        }

        // 检查用户是否激活
        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("User account is disabled");
        }

        // 验证密码
        var passwordValid = _encryptionService.VerifyPassword(password, user.PasswordHash);
        if (!passwordValid)
        {
            throw new UnauthorizedAccessException("Invalid username or password");
        }

        var token = GenerateJwtToken(user);
        return token;
    }

    public async Task<bool> RegisterAsync(string username, string password, string realName, int roleId)
    {
        if (await _context.Users.AnyAsync(u => u.Username == username))
        {
            throw new InvalidOperationException("Username already exists");
        }

        var user = new User
        {
            Username = username,
            PasswordHash = _encryptionService.HashPassword(password),
            RealName = realName,
            RoleId = roleId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        return await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"] ?? "480");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role.Name),
            new Claim("RealName", user.RealName ?? string.Empty)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

