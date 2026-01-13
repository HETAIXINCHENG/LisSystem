using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class SampleService : ISampleService
{
    private readonly LisDbContext _context;

    public SampleService(LisDbContext context)
    {
        _context = context;
    }

    public async Task<List<Sample>> GetAllSamplesAsync()
    {
        return await _context.Samples
            .Include(s => s.Collector)
            .Include(s => s.Receiver)
            .Include(s => s.SampleProjects)
                .ThenInclude(sp => sp.Project)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<Sample?> GetSampleByIdAsync(int id)
    {
        return await _context.Samples
            .Include(s => s.Collector)
            .Include(s => s.Receiver)
            .Include(s => s.SampleProjects)
                .ThenInclude(sp => sp.Project)
            .Include(s => s.TestResults)
                .ThenInclude(tr => tr.Project)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Sample?> GetSampleByBarcodeAsync(string barcode)
    {
        return await _context.Samples
            .Include(s => s.SampleProjects)
                .ThenInclude(sp => sp.Project)
            .FirstOrDefaultAsync(s => s.Barcode == barcode);
    }

    public async Task<Sample> CreateSampleAsync(Sample sample)
    {
        // 自动生成条形码
        if (string.IsNullOrEmpty(sample.Barcode))
        {
            sample.Barcode = GenerateBarcode(sample);
        }

        sample.CreatedAt = DateTime.UtcNow;
        _context.Samples.Add(sample);
        await _context.SaveChangesAsync();
        return sample;
    }

    public async Task<Sample> UpdateSampleAsync(int id, Sample sample)
    {
        var existingSample = await _context.Samples.FindAsync(id);
        if (existingSample == null)
            throw new KeyNotFoundException("Sample not found");

        existingSample.PatientId = sample.PatientId;
        existingSample.PatientName = sample.PatientName;
        existingSample.Gender = sample.Gender;
        existingSample.BirthDate = sample.BirthDate;
        existingSample.Age = sample.Age;
        existingSample.Department = sample.Department;
        existingSample.BedNo = sample.BedNo;
        existingSample.ApplicationNo = sample.ApplicationNo;
        existingSample.CollectionTime = sample.CollectionTime;
        existingSample.AbnormalNote = sample.AbnormalNote;
        existingSample.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existingSample;
    }

    public async Task<bool> UpdateSampleStatusAsync(int id, SampleStatus status)
    {
        var sample = await _context.Samples
            .Include(s => s.SampleProjects)
                .ThenInclude(sp => sp.Project) // 需要Include Project才能获取Unit
            .Include(s => s.TestResults)
            .FirstOrDefaultAsync(s => s.Id == id);
        
        if (sample == null)
            return false;

        sample.Status = status;
        sample.UpdatedAt = DateTime.UtcNow;

        if (status == SampleStatus.Received)
        {
            sample.ReceiveTime = DateTime.UtcNow;
        }
        else if (status == SampleStatus.Completed)
        {
            // 当样本状态变为"完成"时，自动为该样本的所有项目创建检验结果记录
            var existingProjectIds = sample.TestResults.Select(tr => tr.ProjectId).ToList();
            
            foreach (var sampleProject in sample.SampleProjects)
            {
                // 如果该项目的检验结果还不存在，则创建
                if (!existingProjectIds.Contains(sampleProject.ProjectId))
                {
                    var testResult = new TestResult
                    {
                        SampleId = sample.Id,
                        ProjectId = sampleProject.ProjectId,
                        ResultValue = null, // 初始为空，等待录入
                        Unit = sampleProject.Project?.Unit, // 从Project获取单位
                        Status = ResultStatus.Pending, // 待检测
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.TestResults.Add(testResult);
                }
            }
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RegisterSampleAsync(Sample sample, List<int> projectIds)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 验证采集员ID是否存在
            if (sample.CollectorId.HasValue)
            {
                var collectorExists = await _context.Users.AnyAsync(u => u.Id == sample.CollectorId.Value);
                if (!collectorExists)
                {
                    // 如果采集员不存在，设置为 null
                    sample.CollectorId = null;
                }
            }

            // 创建样本
            if (string.IsNullOrEmpty(sample.Barcode))
            {
                sample.Barcode = GenerateBarcode(sample);
            }
            sample.CreatedAt = DateTime.UtcNow;
            _context.Samples.Add(sample);
            await _context.SaveChangesAsync();

            // 关联项目
            foreach (var projectId in projectIds)
            {
                var sampleProject = new SampleProject
                {
                    SampleId = sample.Id,
                    ProjectId = projectId
                };
                _context.SampleProjects.Add(sampleProject);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<Sample> CreateSampleFromRequestAsync(int testRequestId, int? collectorId)
    {
        // 获取申请单信息
        var request = await _context.TestRequests
            .Include(tr => tr.TestRequestProjects)
            .FirstOrDefaultAsync(tr => tr.Id == testRequestId);

        if (request == null)
            throw new KeyNotFoundException("Test request not found");

        if (request.Status != RequestStatus.Approved)
            throw new InvalidOperationException("只能从已批准的申请单创建样本");

        // 检查是否已经创建过样本
        var existingSample = await _context.Samples
            .FirstOrDefaultAsync(s => s.TestRequestId == testRequestId);
        if (existingSample != null)
            throw new InvalidOperationException("该申请单已经创建过样本");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 创建样本
            var sample = new Sample
            {
                Barcode = GenerateBarcode(null), // 生成条形码
                PatientId = request.PatientId,
                PatientName = request.PatientName,
                Gender = request.Gender,
                BirthDate = request.BirthDate,
                Age = request.Age,
                Department = request.Department,
                BedNo = request.BedNo,
                ApplicationNo = request.RequestNo, // 使用申请单号
                TestRequestId = testRequestId, // 关联申请单
                SpecimenTypeId = request.SpecimenTypeId,
                CollectionTime = request.CollectionTime ?? DateTime.UtcNow,
                Status = SampleStatus.PendingCollection, // 待采集
                CollectorId = collectorId,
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

            // 更新申请单状态为已采集
            request.Status = RequestStatus.Collected;
            request.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return sample;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> ReceiveSampleAsync(int id, int receiverId)
    {
        var sample = await _context.Samples.FindAsync(id);
        if (sample == null)
            return false;

        sample.Status = SampleStatus.Received;
        sample.ReceiverId = receiverId;
        sample.ReceiveTime = DateTime.UtcNow;
        sample.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    private string GenerateBarcode(Sample? sample = null)
    {
        // 生成条形码：日期 + 序号（确保唯一性）
        var datePrefix = DateTime.UtcNow.ToString("yyyyMMdd");
        var sequence = GetNextSequenceNumber(datePrefix);
        return $"{datePrefix}{sequence:D6}";
    }

    private int GetNextSequenceNumber(string datePrefix)
    {
        // 获取当天已存在的最大序号
        var existingBarcodes = _context.Samples
            .Where(s => s.Barcode.StartsWith(datePrefix))
            .Select(s => s.Barcode)
            .ToList();

        if (!existingBarcodes.Any())
        {
            return 1;
        }

        // 提取序号并找到最大值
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

        return maxSequence + 1;
    }
}

