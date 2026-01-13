using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class ReagentService : IReagentService
{
    private readonly LisDbContext _context;

    public ReagentService(LisDbContext context)
    {
        _context = context;
    }

    public async Task<List<Reagent>> GetAllReagentsAsync()
    {
        return await _context.Reagents
            .Include(r => r.ReagentProjects)
                .ThenInclude(rp => rp.Project)
            .ToListAsync();
    }

    public async Task<Reagent?> GetReagentByIdAsync(int id)
    {
        return await _context.Reagents
            .Include(r => r.ReagentProjects)
            .Include(r => r.ReagentUsages)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Reagent> CreateReagentAsync(Reagent reagent)
    {
        reagent.CreatedAt = DateTime.UtcNow;
        UpdateReagentStatus(reagent);
        _context.Reagents.Add(reagent);
        await _context.SaveChangesAsync();
        return reagent;
    }

    public async Task<Reagent> UpdateReagentAsync(int id, Reagent reagent)
    {
        var existingReagent = await _context.Reagents.FindAsync(id);
        if (existingReagent == null)
            throw new KeyNotFoundException("Reagent not found");

        existingReagent.Name = reagent.Name;
        existingReagent.Manufacturer = reagent.Manufacturer;
        existingReagent.LotNumber = reagent.LotNumber;
        existingReagent.ProductionDate = reagent.ProductionDate;
        existingReagent.ExpiryDate = reagent.ExpiryDate;
        existingReagent.OpenDate = reagent.OpenDate;
        existingReagent.OpenExpiryDays = reagent.OpenExpiryDays;
        existingReagent.Quantity = reagent.Quantity;
        existingReagent.Unit = reagent.Unit;
        existingReagent.MinStock = reagent.MinStock;
        existingReagent.UpdatedAt = DateTime.UtcNow;

        UpdateReagentStatus(existingReagent);
        await _context.SaveChangesAsync();
        return existingReagent;
    }

    public async Task<bool> UseReagentAsync(int reagentId, int projectId, decimal quantity, int userId)
    {
        var reagent = await _context.Reagents.FindAsync(reagentId);
        if (reagent == null || reagent.Quantity < quantity)
            return false;

        // 检查试剂项目关联，获取用量
        var reagentProject = await _context.ReagentProjects
            .FirstOrDefaultAsync(rp => rp.ReagentId == reagentId && rp.ProjectId == projectId);

        if (reagentProject != null)
        {
            quantity = reagentProject.UsagePerTest;
        }

        // 扣减库存
        reagent.Quantity -= quantity;
        reagent.UpdatedAt = DateTime.UtcNow;
        UpdateReagentStatus(reagent);

        // 记录使用
        var usage = new ReagentUsage
        {
            ReagentId = reagentId,
            Quantity = quantity,
            UsedBy = userId,
            UsedAt = DateTime.UtcNow
        };
        _context.ReagentUsages.Add(usage);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Reagent>> GetLowStockReagentsAsync()
    {
        return await _context.Reagents
            .Where(r => r.Quantity.HasValue && r.MinStock.HasValue 
                && r.Quantity.Value <= r.MinStock.Value)
            .ToListAsync();
    }

    public async Task<List<Reagent>> GetExpiredReagentsAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.Reagents
            .Where(r => (r.ExpiryDate.HasValue && r.ExpiryDate.Value < now)
                || (r.OpenDate.HasValue && r.OpenExpiryDays.HasValue 
                    && r.OpenDate.Value.AddDays(r.OpenExpiryDays.Value) < now))
            .ToListAsync();
    }

    private void UpdateReagentStatus(Reagent reagent)
    {
        var now = DateTime.UtcNow;

        // 检查是否过期
        if (reagent.ExpiryDate.HasValue && reagent.ExpiryDate.Value < now)
        {
            reagent.Status = ReagentStatus.Expired;
            return;
        }

        // 检查开瓶是否过期
        if (reagent.OpenDate.HasValue && reagent.OpenExpiryDays.HasValue)
        {
            var openExpiryDate = reagent.OpenDate.Value.AddDays(reagent.OpenExpiryDays.Value);
            if (openExpiryDate < now)
            {
                reagent.Status = ReagentStatus.OpenedExpired;
                return;
            }
        }

        // 检查近效期（30天内）
        if (reagent.ExpiryDate.HasValue && reagent.ExpiryDate.Value <= now.AddDays(30))
        {
            reagent.Status = ReagentStatus.NearExpiry;
            return;
        }

        // 检查库存
        if (reagent.Quantity.HasValue && reagent.MinStock.HasValue 
            && reagent.Quantity.Value <= reagent.MinStock.Value)
        {
            reagent.Status = ReagentStatus.LowStock;
            return;
        }

        reagent.Status = ReagentStatus.Normal;
    }
}

