using Lis.Api.Models;

namespace Lis.Api.Services;

public interface IReagentService
{
    Task<List<Reagent>> GetAllReagentsAsync();
    Task<Reagent?> GetReagentByIdAsync(int id);
    Task<Reagent> CreateReagentAsync(Reagent reagent);
    Task<Reagent> UpdateReagentAsync(int id, Reagent reagent);
    Task<bool> UseReagentAsync(int reagentId, int projectId, decimal quantity, int userId);
    Task<List<Reagent>> GetLowStockReagentsAsync();
    Task<List<Reagent>> GetExpiredReagentsAsync();
}

