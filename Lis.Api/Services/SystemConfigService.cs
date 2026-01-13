using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Lis.Api.Services;

public class SystemConfigService : ISystemConfigService
{
    private readonly LisDbContext _context;

    public SystemConfigService(LisDbContext context)
    {
        _context = context;
    }

    public async Task<List<SystemConfig>> GetAllConfigsAsync()
    {
        return await _context.SystemConfigs
            .AsNoTracking()
            .OrderBy(sc => sc.Category)
            .ThenBy(sc => sc.ConfigKey)
            .ToListAsync();
    }

    public async Task<SystemConfig?> GetConfigByKeyAsync(string key)
    {
        return await _context.SystemConfigs
            .AsNoTracking()
            .FirstOrDefaultAsync(sc => sc.ConfigKey == key);
    }

    public async Task<SystemConfig> CreateOrUpdateConfigAsync(string key, string value, string? category = null)
    {
        var existing = await _context.SystemConfigs
            .FirstOrDefaultAsync(sc => sc.ConfigKey == key);

        if (existing != null)
        {
            existing.ConfigValue = value;
            if (!string.IsNullOrEmpty(category))
                existing.Category = category;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            existing = new SystemConfig
            {
                ConfigKey = key,
                ConfigValue = value,
                Category = category,
                CreatedAt = DateTime.UtcNow
            };
            _context.SystemConfigs.Add(existing);
        }

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteConfigAsync(string key)
    {
        var config = await _context.SystemConfigs.FirstOrDefaultAsync(sc => sc.ConfigKey == key);
        if (config == null || config.IsSystem)
            return false;

        _context.SystemConfigs.Remove(config);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<string?> GetConfigValueAsync(string key)
    {
        var config = await GetConfigByKeyAsync(key);
        return config?.ConfigValue;
    }

    public async Task<T?> GetConfigValueAsync<T>(string key) where T : struct
    {
        var value = await GetConfigValueAsync(key);
        if (string.IsNullOrEmpty(value))
            return null;

        try
        {
            if (typeof(T) == typeof(bool))
                return (T)(object)bool.Parse(value);
            if (typeof(T) == typeof(int))
                return (T)(object)int.Parse(value);
            if (typeof(T) == typeof(decimal))
                return (T)(object)decimal.Parse(value);
            if (typeof(T) == typeof(double))
                return (T)(object)double.Parse(value);
            if (typeof(T) == typeof(DateTime))
                return (T)(object)DateTime.Parse(value);

            return JsonSerializer.Deserialize<T>(value);
        }
        catch
        {
            return null;
        }
    }
}

