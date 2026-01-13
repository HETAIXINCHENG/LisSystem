using Lis.Api.Models;

namespace Lis.Api.Services;

public interface ISpecimenTypeService
{
    Task<List<SpecimenType>> GetAllSpecimenTypesAsync();
    Task<SpecimenType?> GetSpecimenTypeByIdAsync(int id);
    Task<SpecimenType> CreateSpecimenTypeAsync(SpecimenType specimenType);
    Task<SpecimenType> UpdateSpecimenTypeAsync(int id, SpecimenType specimenType);
    Task<bool> DeleteSpecimenTypeAsync(int id);
}

