namespace Lis.Api.DTOs;

public class CreateTestRequestDto
{
    public string? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? Gender { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Age { get; set; }
    public string? Department { get; set; }
    public string? BedNo { get; set; }
    public string? DoctorName { get; set; }
    public string? DoctorCode { get; set; }
    public int? SpecimenTypeId { get; set; }
    public DateTime? CollectionTime { get; set; }
    public string? ClinicalDiagnosis { get; set; }
    public string? ClinicalSymptoms { get; set; }
    public string? Remark { get; set; }
    public List<int> ProjectIds { get; set; } = new();
}

public class UpdateTestRequestDto
{
    public string? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? Gender { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Age { get; set; }
    public string? Department { get; set; }
    public string? BedNo { get; set; }
    public string? DoctorName { get; set; }
    public string? DoctorCode { get; set; }
    public int? SpecimenTypeId { get; set; }
    public DateTime? CollectionTime { get; set; }
    public string? ClinicalDiagnosis { get; set; }
    public string? ClinicalSymptoms { get; set; }
    public string? Remark { get; set; }
    public List<int> ProjectIds { get; set; } = new();
}

public class ApproveRequestDto
{
    public int? CollectorId { get; set; }
}

public class CreateSampleFromRequestDto
{
    public int? CollectorId { get; set; }
}

