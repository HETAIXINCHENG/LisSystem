using Lis.Api.Models;

namespace Lis.Api.Services;

public interface IProjectService
{
    Task<List<Project>> GetAllProjectsAsync();
    Task<Project?> GetProjectByIdAsync(int id);
    Task<Project> CreateProjectAsync(Project project);
    Task<Project> UpdateProjectAsync(int id, Project project);
    Task<bool> DeleteProjectAsync(int id);
    Task<List<ProjectPackage>> GetAllPackagesAsync();
    Task<ProjectPackage> CreatePackageAsync(ProjectPackage package, List<int> projectIds);
    Task<List<ProjectReferenceRange>> GetReferenceRangesAsync(int projectId);
    Task<ProjectReferenceRange> AddReferenceRangeAsync(ProjectReferenceRange range);
}

