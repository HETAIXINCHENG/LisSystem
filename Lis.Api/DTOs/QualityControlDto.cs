namespace Lis.Api.DTOs;

public class CreateQCDto
{
    public int ProjectId { get; set; }
    public string ControlLevel { get; set; } = string.Empty;
    public string? ControlLot { get; set; }
    public decimal ResultValue { get; set; }
    public DateTime? TestDate { get; set; }
    public string? InstrumentId { get; set; }
    public int TesterId { get; set; }
}

public class CreateQCRuleDto
{
    public int ProjectId { get; set; }
    public string RuleName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Mean { get; set; }
    public decimal? SD { get; set; }
    public decimal? CV { get; set; }
}

