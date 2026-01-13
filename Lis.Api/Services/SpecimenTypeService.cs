using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class SpecimenTypeService : ISpecimenTypeService
{
    private readonly LisDbContext _context;

    public SpecimenTypeService(LisDbContext context)
    {
        _context = context;
    }

    public async Task<List<SpecimenType>> GetAllSpecimenTypesAsync()
    {
        return await _context.SpecimenTypes
            .AsNoTracking()
            .OrderBy(st => st.Name)
            .ToListAsync();
    }

    public async Task<SpecimenType?> GetSpecimenTypeByIdAsync(int id)
    {
        return await _context.SpecimenTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(st => st.Id == id);
    }

    public async Task<SpecimenType> CreateSpecimenTypeAsync(SpecimenType specimenType)
    {
        specimenType.CreatedAt = DateTime.UtcNow;
        _context.SpecimenTypes.Add(specimenType);
        await _context.SaveChangesAsync();
        return specimenType;
    }

    public async Task<SpecimenType> UpdateSpecimenTypeAsync(int id, SpecimenType specimenType)
    {
        var existing = await _context.SpecimenTypes.FindAsync(id);
        if (existing == null)
            throw new KeyNotFoundException("Specimen type not found");

        existing.Code = specimenType.Code;
        existing.Name = specimenType.Name;
        existing.Description = specimenType.Description;
        existing.Category = specimenType.Category;
        existing.StorageTemperature = specimenType.StorageTemperature;
        existing.StorageHours = specimenType.StorageHours;
        existing.CollectionInstructions = specimenType.CollectionInstructions;
        existing.StorageInstructions = specimenType.StorageInstructions;
        existing.IsActive = specimenType.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteSpecimenTypeAsync(int id)
    {
        var specimenType = await _context.SpecimenTypes.FindAsync(id);
        if (specimenType == null)
            return false;

        _context.SpecimenTypes.Remove(specimenType);
        await _context.SaveChangesAsync();
        return true;
    }
}

