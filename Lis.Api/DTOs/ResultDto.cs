namespace Lis.Api.DTOs;

public class CreateResultDto
{
    public int SampleId { get; set; }
    public int ProjectId { get; set; }
    public string? ResultValue { get; set; }
    public string? Unit { get; set; }
    public string? Note { get; set; }
    public string? InstrumentId { get; set; }
    public string? InstrumentName { get; set; }
}

public class UpdateResultDto
{
    public string? ResultValue { get; set; }
    public string? Unit { get; set; }
    public string? Note { get; set; }
    public string? Reason { get; set; }
}

public class HandleCriticalValueDto
{
    public string Doctor { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Note { get; set; }
}

