using Lis.Api.Models;

namespace Lis.Api.Services;

public interface ISampleService
{
    Task<List<Sample>> GetAllSamplesAsync();
    Task<Sample?> GetSampleByIdAsync(int id);
    Task<Sample?> GetSampleByBarcodeAsync(string barcode);
    Task<Sample> CreateSampleAsync(Sample sample);
    Task<Sample> UpdateSampleAsync(int id, Sample sample);
    Task<bool> UpdateSampleStatusAsync(int id, SampleStatus status);
    Task<bool> RegisterSampleAsync(Sample sample, List<int> projectIds);
    Task<Sample> CreateSampleFromRequestAsync(int testRequestId, int? collectorId);
    Task<bool> ReceiveSampleAsync(int id, int receiverId);
}

