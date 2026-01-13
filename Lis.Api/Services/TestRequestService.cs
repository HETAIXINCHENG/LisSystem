using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class TestRequestService : ITestRequestService
{
    private readonly LisDbContext _context;
    private readonly ISampleService _sampleService;

    public TestRequestService(LisDbContext context, ISampleService sampleService)
    {
        _context = context;
        _sampleService = sampleService;
    }

    public async Task<List<TestRequest>> GetAllRequestsAsync()
    {
        return await _context.TestRequests
            .Include(tr => tr.SpecimenType)
            .Include(tr => tr.RequestUser)
            .Include(tr => tr.TestRequestProjects)
                .ThenInclude(trp => trp.Project)
            .AsNoTracking()
            .OrderByDescending(tr => tr.CreatedAt)
            .ToListAsync();
    }

    public async Task<TestRequest?> GetRequestByIdAsync(int id)
    {
        return await _context.TestRequests
            .Include(tr => tr.SpecimenType)
            .Include(tr => tr.RequestUser)
            .Include(tr => tr.TestRequestProjects)
                .ThenInclude(trp => trp.Project)
            .AsNoTracking()
            .FirstOrDefaultAsync(tr => tr.Id == id);
    }

    public async Task<TestRequest> CreateRequestAsync(TestRequest request)
    {
        request.RequestNo = GenerateRequestNo();
        request.CreatedAt = DateTime.UtcNow;
        request.Status = RequestStatus.Pending;

        _context.TestRequests.Add(request);
        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<TestRequest> UpdateRequestAsync(int id, TestRequest request)
    {
        var existing = await _context.TestRequests
            .Include(tr => tr.TestRequestProjects)
            .FirstOrDefaultAsync(tr => tr.Id == id);

        if (existing == null)
            throw new KeyNotFoundException("Test request not found");

        existing.PatientId = request.PatientId;
        existing.PatientName = request.PatientName;
        existing.Gender = request.Gender;
        existing.BirthDate = request.BirthDate;
        existing.Age = request.Age;
        existing.Department = request.Department;
        existing.BedNo = request.BedNo;
        existing.DoctorName = request.DoctorName;
        existing.DoctorCode = request.DoctorCode;
        existing.SpecimenTypeId = request.SpecimenTypeId;
        existing.CollectionTime = request.CollectionTime;
        existing.ClinicalDiagnosis = request.ClinicalDiagnosis;
        existing.ClinicalSymptoms = request.ClinicalSymptoms;
        existing.Remark = request.Remark;
        existing.UpdatedAt = DateTime.UtcNow;

        // 更新项目
        _context.TestRequestProjects.RemoveRange(existing.TestRequestProjects);
        existing.TestRequestProjects = request.TestRequestProjects;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteRequestAsync(int id)
    {
        var request = await _context.TestRequests.FindAsync(id);
        if (request == null)
            return false;

        _context.TestRequests.Remove(request);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ApproveRequestAsync(int id, int userId, int? collectorId = null)
    {
        var request = await _context.TestRequests
            .Include(tr => tr.TestRequestProjects)
                .ThenInclude(trp => trp.Project)
            .FirstOrDefaultAsync(tr => tr.Id == id);
        
        if (request == null)
            return false;

        // 检查是否已经创建过样本
        var existingSample = await _context.Samples
            .FirstOrDefaultAsync(s => s.TestRequestId == id);
        
        // 如果已经创建过样本，直接返回true
        if (existingSample != null)
            return true;

        // 如果状态不是待处理，但也没有样本，可能是之前批准失败，允许重新批准
        if (request.Status != RequestStatus.Pending && request.Status != RequestStatus.Approved)
            throw new InvalidOperationException($"申请单状态为 {request.Status}，无法批准");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 更新申请单状态为已批准（如果还不是已批准状态）
            if (request.Status != RequestStatus.Approved)
            {
                request.Status = RequestStatus.Approved;
                request.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            // 再次检查是否已经创建过样本（防止并发问题）
            existingSample = await _context.Samples
                .FirstOrDefaultAsync(s => s.TestRequestId == id);
            
            if (existingSample == null)
            {
                // 自动创建样本（直接在这里创建，不使用嵌套事务）
                var collectorIdValue = collectorId ?? userId; // 如果没有指定采集员，使用批准人ID
                
                // 生成条形码（使用与SampleService相同的逻辑）
                var datePrefix = DateTime.UtcNow.ToString("yyyyMMdd");
                var existingBarcodes = await _context.Samples
                    .Where(s => s.Barcode != null && s.Barcode.StartsWith(datePrefix))
                    .Select(s => s.Barcode)
                    .ToListAsync();

                int sequence;
                if (!existingBarcodes.Any())
                {
                    sequence = 1;
                }
                else
                {
                    var maxSequence = existingBarcodes
                        .Where(b => b.Length >= datePrefix.Length + 6)
                        .Select(b =>
                        {
                            var sequencePart = b.Substring(datePrefix.Length);
                            if (int.TryParse(sequencePart, out var seq))
                            {
                                return seq;
                            }
                            return 0;
                        })
                        .DefaultIfEmpty(0)
                        .Max();
                    sequence = maxSequence + 1;
                }
                var barcode = $"{datePrefix}{sequence:D6}";
                
                // 创建样本对象
                var sample = new Sample
                {
                    Barcode = barcode,
                    PatientId = request.PatientId,
                    PatientName = request.PatientName,
                    Gender = request.Gender,
                    BirthDate = request.BirthDate,
                    Age = request.Age,
                    Department = request.Department,
                    BedNo = request.BedNo,
                    ApplicationNo = request.RequestNo, // 使用申请单号
                    TestRequestId = id, // 关联申请单
                    SpecimenTypeId = request.SpecimenTypeId,
                    CollectionTime = request.CollectionTime ?? DateTime.UtcNow,
                    Status = SampleStatus.PendingCollection, // 待采集
                    CollectorId = collectorIdValue,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Samples.Add(sample);
                await _context.SaveChangesAsync();

                // 关联项目（从申请单的项目复制）
                foreach (var requestProject in request.TestRequestProjects)
                {
                    var sampleProject = new SampleProject
                    {
                        SampleId = sample.Id,
                        ProjectId = requestProject.ProjectId
                    };
                    _context.SampleProjects.Add(sampleProject);
                }

                await _context.SaveChangesAsync();
                
                // 更新申请单状态为已采集（样本已创建）
                request.Status = RequestStatus.Collected;
                request.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            await transaction.CommitAsync();
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> CancelRequestAsync(int id, int userId)
    {
        var request = await _context.TestRequests.FindAsync(id);
        if (request == null)
            return false;

        request.Status = RequestStatus.Cancelled;
        request.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    private string GenerateRequestNo()
    {
        var date = DateTime.UtcNow.ToString("yyyyMMdd");
        var count = _context.TestRequests.Count(tr => tr.RequestNo.StartsWith($"REQ{date}"));
        return $"REQ{date}{(count + 1):D6}";
    }
}

