using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class TestMethodService : ITestMethodService
{
    private readonly LisDbContext _context;

    public TestMethodService(LisDbContext context)
    {
        _context = context;
    }

    public async Task<List<TestMethod>> GetAllTestMethodsAsync()
    {
        return await _context.TestMethods
            .AsNoTracking()
            .OrderBy(tm => tm.Name)
            .ToListAsync();
    }

    public async Task<TestMethod?> GetTestMethodByIdAsync(int id)
    {
        return await _context.TestMethods
            .AsNoTracking()
            .FirstOrDefaultAsync(tm => tm.Id == id);
    }

    public async Task<TestMethod> CreateTestMethodAsync(TestMethod testMethod)
    {
        testMethod.CreatedAt = DateTime.UtcNow;
        _context.TestMethods.Add(testMethod);
        await _context.SaveChangesAsync();
        return testMethod;
    }

    public async Task<TestMethod> UpdateTestMethodAsync(int id, TestMethod testMethod)
    {
        var existing = await _context.TestMethods.FindAsync(id);
        if (existing == null)
            throw new KeyNotFoundException("Test method not found");

        existing.Code = testMethod.Code;
        existing.Name = testMethod.Name;
        existing.Description = testMethod.Description;
        existing.Category = testMethod.Category;
        existing.Principle = testMethod.Principle;
        existing.IsActive = testMethod.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteTestMethodAsync(int id)
    {
        var testMethod = await _context.TestMethods.FindAsync(id);
        if (testMethod == null)
            return false;

        _context.TestMethods.Remove(testMethod);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<TestMethod>> GetMethodsByProjectIdAsync(int projectId)
    {
        return await _context.ProjectMethods
            .Include(pm => pm.TestMethod)
            .Where(pm => pm.ProjectId == projectId)
            .Select(pm => pm.TestMethod)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> AssignMethodToProjectAsync(int projectId, int methodId, bool isDefault)
    {
        var existing = await _context.ProjectMethods
            .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.TestMethodId == methodId);

        if (existing != null)
            return false;

        // 如果设置为默认，先取消其他默认方法
        if (isDefault)
        {
            var defaultMethods = await _context.ProjectMethods
                .Where(pm => pm.ProjectId == projectId && pm.IsDefault)
                .ToListAsync();
            foreach (var dm in defaultMethods)
            {
                dm.IsDefault = false;
            }
        }

        var projectMethod = new ProjectMethod
        {
            ProjectId = projectId,
            TestMethodId = methodId,
            IsDefault = isDefault
        };

        _context.ProjectMethods.Add(projectMethod);
        await _context.SaveChangesAsync();
        return true;
    }
}

