using Lis.Api.Models;

namespace Lis.Api.Services;

public interface ITestRequestService
{
    Task<List<TestRequest>> GetAllRequestsAsync();
    Task<TestRequest?> GetRequestByIdAsync(int id);
    Task<TestRequest> CreateRequestAsync(TestRequest request);
    Task<TestRequest> UpdateRequestAsync(int id, TestRequest request);
    Task<bool> DeleteRequestAsync(int id);
    Task<bool> ApproveRequestAsync(int id, int userId, int? collectorId = null);
    Task<bool> CancelRequestAsync(int id, int userId);
}

