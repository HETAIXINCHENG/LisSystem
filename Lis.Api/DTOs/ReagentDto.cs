namespace Lis.Api.DTOs;

public class CreateReagentDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Manufacturer { get; set; }
    public string? LotNumber { get; set; }
    public DateTime? ProductionDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public DateTime? OpenDate { get; set; }
    public int? OpenExpiryDays { get; set; }
    public decimal? Quantity { get; set; }
    public string? Unit { get; set; }
    public decimal? MinStock { get; set; }
}

public class UpdateReagentDto
{
    public string Name { get; set; } = string.Empty;
    public string? Manufacturer { get; set; }
    public string? LotNumber { get; set; }
    public DateTime? ProductionDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public DateTime? OpenDate { get; set; }
    public int? OpenExpiryDays { get; set; }
    public decimal? Quantity { get; set; }
    public string? Unit { get; set; }
    public decimal? MinStock { get; set; }
}

public class UseReagentDto
{
    public int ProjectId { get; set; }
    public decimal Quantity { get; set; }
}

