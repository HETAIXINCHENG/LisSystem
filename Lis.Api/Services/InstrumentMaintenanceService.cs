using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class InstrumentMaintenanceService : IInstrumentMaintenanceService
{
    private readonly LisDbContext _context;

    public InstrumentMaintenanceService(LisDbContext context)
    {
        _context = context;
    }

    public async Task<List<InstrumentMaintenance>> GetAllMaintenancesAsync()
    {
        return await _context.InstrumentMaintenances
            .Include(im => im.Instrument)
            .Include(im => im.MaintenanceUser)
            .AsNoTracking()
            .OrderByDescending(im => im.MaintenanceDate)
            .ToListAsync();
    }

    public async Task<List<InstrumentMaintenance>> GetMaintenancesByInstrumentIdAsync(int instrumentId)
    {
        return await _context.InstrumentMaintenances
            .Include(im => im.MaintenanceUser)
            .Where(im => im.InstrumentId == instrumentId)
            .AsNoTracking()
            .OrderByDescending(im => im.MaintenanceDate)
            .ToListAsync();
    }

    public async Task<InstrumentMaintenance?> GetMaintenanceByIdAsync(int id)
    {
        return await _context.InstrumentMaintenances
            .Include(im => im.Instrument)
            .Include(im => im.MaintenanceUser)
            .AsNoTracking()
            .FirstOrDefaultAsync(im => im.Id == id);
    }

    public async Task<InstrumentMaintenance> CreateMaintenanceAsync(InstrumentMaintenance maintenance)
    {
        maintenance.CreatedAt = DateTime.UtcNow;
        _context.InstrumentMaintenances.Add(maintenance);
        await _context.SaveChangesAsync();
        return maintenance;
    }

    public async Task<InstrumentMaintenance> UpdateMaintenanceAsync(int id, InstrumentMaintenance maintenance)
    {
        var existing = await _context.InstrumentMaintenances.FindAsync(id);
        if (existing == null)
            throw new KeyNotFoundException("Instrument maintenance not found");

        existing.MaintenanceType = maintenance.MaintenanceType;
        existing.Title = maintenance.Title;
        existing.Description = maintenance.Description;
        existing.MaintenanceDate = maintenance.MaintenanceDate;
        existing.NextMaintenanceDate = maintenance.NextMaintenanceDate;
        existing.MaintenancePerson = maintenance.MaintenancePerson;
        existing.MaintenanceUserId = maintenance.MaintenanceUserId;
        existing.Vendor = maintenance.Vendor;
        existing.Cost = maintenance.Cost;
        existing.Status = maintenance.Status;
        existing.Notes = maintenance.Notes;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteMaintenanceAsync(int id)
    {
        var maintenance = await _context.InstrumentMaintenances.FindAsync(id);
        if (maintenance == null)
            return false;

        _context.InstrumentMaintenances.Remove(maintenance);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<InstrumentMaintenance>> GetUpcomingMaintenancesAsync(int days = 7)
    {
        var startDate = DateTime.UtcNow;
        var endDate = startDate.AddDays(days);

        return await _context.InstrumentMaintenances
            .Include(im => im.Instrument)
            .Where(im => im.NextMaintenanceDate.HasValue 
                && im.NextMaintenanceDate >= startDate 
                && im.NextMaintenanceDate <= endDate
                && im.Status != MaintenanceStatus.Cancelled)
            .AsNoTracking()
            .OrderBy(im => im.NextMaintenanceDate)
            .ToListAsync();
    }
}

