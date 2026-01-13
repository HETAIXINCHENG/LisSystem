using Lis.Api.Models;

namespace Lis.Api.DTOs;

public class CreateSampleDto
{
    public string? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? Gender { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Age { get; set; }
    public string? Department { get; set; }
    public string? BedNo { get; set; }
    public string? ApplicationNo { get; set; }
    public DateTime? CollectionTime { get; set; }
    public int? CollectorId { get; set; }
}

public class RegisterSampleDto : CreateSampleDto
{
    public List<int> ProjectIds { get; set; } = new();
}

public class UpdateSampleDto
{
    public string? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? Gender { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Age { get; set; }
    public string? Department { get; set; }
    public string? BedNo { get; set; }
    public string? ApplicationNo { get; set; }
    public DateTime? CollectionTime { get; set; }
    public string? AbnormalNote { get; set; }
}

public class UpdateSampleStatusDto
{
    public SampleStatus Status { get; set; }
}

public class ReceiveSampleDto
{
    public int ReceiverId { get; set; }
}

