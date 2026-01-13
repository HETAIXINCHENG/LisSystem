using Lis.Api.Models;

namespace Lis.Api.Services;

public interface ITestMethodService
{
    Task<List<TestMethod>> GetAllTestMethodsAsync();
    Task<TestMethod?> GetTestMethodByIdAsync(int id);
    Task<TestMethod> CreateTestMethodAsync(TestMethod testMethod);
    Task<TestMethod> UpdateTestMethodAsync(int id, TestMethod testMethod);
    Task<bool> DeleteTestMethodAsync(int id);
    Task<List<TestMethod>> GetMethodsByProjectIdAsync(int projectId);
    Task<bool> AssignMethodToProjectAsync(int projectId, int methodId, bool isDefault);
}

