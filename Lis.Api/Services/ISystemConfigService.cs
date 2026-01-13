using Lis.Api.Models;

namespace Lis.Api.Services;

public interface ISystemConfigService
{
    Task<List<SystemConfig>> GetAllConfigsAsync();
    Task<SystemConfig?> GetConfigByKeyAsync(string key);
    Task<SystemConfig> CreateOrUpdateConfigAsync(string key, string value, string? category = null);
    Task<bool> DeleteConfigAsync(string key);
    Task<string?> GetConfigValueAsync(string key);
    Task<T?> GetConfigValueAsync<T>(string key) where T : struct;
}

