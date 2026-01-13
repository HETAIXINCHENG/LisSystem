namespace Lis.Api.DTOs;

public class CreateProjectDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public string? DataType { get; set; }
    public string? Category { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public string? CriticalLow { get; set; }
    public string? CriticalHigh { get; set; }
}

public class UpdateProjectDto
{
    public string Name { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public string? DataType { get; set; }
    public string? Category { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public string? CriticalLow { get; set; }
    public string? CriticalHigh { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CreatePackageDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Department { get; set; }
    public string? DiseaseType { get; set; }
    public string? Description { get; set; }
    public List<int> ProjectIds { get; set; } = new();
}

public class CreateReferenceRangeDto
{
    public string? Gender { get; set; }
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }
    public int? MinPregnancyWeek { get; set; }
    public int? MaxPregnancyWeek { get; set; }
    public string? ReferenceLow { get; set; }
    public string? ReferenceHigh { get; set; }
    public string? Description { get; set; }
}
