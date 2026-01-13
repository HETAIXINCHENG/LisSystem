namespace Lis.Api.DTOs;

public class GenerateReportDto
{
    public int SampleId { get; set; }
    public string? ReportType { get; set; }
}

public class PrintReportDto
{
    public string Location { get; set; } = string.Empty;
}

