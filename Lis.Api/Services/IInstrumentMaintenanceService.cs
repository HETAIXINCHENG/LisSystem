using Lis.Api.Models;

namespace Lis.Api.Services;

public interface IInstrumentMaintenanceService
{
    Task<List<InstrumentMaintenance>> GetAllMaintenancesAsync();
    Task<List<InstrumentMaintenance>> GetMaintenancesByInstrumentIdAsync(int instrumentId);
    Task<InstrumentMaintenance?> GetMaintenanceByIdAsync(int id);
    Task<InstrumentMaintenance> CreateMaintenanceAsync(InstrumentMaintenance maintenance);
    Task<InstrumentMaintenance> UpdateMaintenanceAsync(int id, InstrumentMaintenance maintenance);
    Task<bool> DeleteMaintenanceAsync(int id);
    Task<List<InstrumentMaintenance>> GetUpcomingMaintenancesAsync(int days = 7);
}

