using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Services;

public class ProjectService : IProjectService
{
    private readonly LisDbContext _context;

    public ProjectService(LisDbContext context)
    {
        _context = context;
    }

    public async Task<List<Project>> GetAllProjectsAsync()
    {
        return await _context.Projects
            .Where(p => p.IsActive)
            .Include(p => p.ReferenceRanges)
            .OrderBy(p => p.Category)
            .ThenBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<Project?> GetProjectByIdAsync(int id)
    {
        return await _context.Projects
            .Include(p => p.ReferenceRanges)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Project> CreateProjectAsync(Project project)
    {
        // 检查Code是否已存在
        var existingProject = await _context.Projects
            .FirstOrDefaultAsync(p => p.Code == project.Code && p.IsActive);
        
        if (existingProject != null)
        {
            throw new InvalidOperationException($"项目代码 '{project.Code}' 已存在");
        }

        project.CreatedAt = DateTime.UtcNow;
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task<Project> UpdateProjectAsync(int id, Project project)
    {
        var existingProject = await _context.Projects.FindAsync(id);
        if (existingProject == null)
            throw new KeyNotFoundException("Project not found");

        // 如果Code被修改，检查新Code是否已存在
        if (existingProject.Code != project.Code)
        {
            var duplicateProject = await _context.Projects
                .FirstOrDefaultAsync(p => p.Code == project.Code && p.Id != id && p.IsActive);
            
            if (duplicateProject != null)
            {
                throw new InvalidOperationException($"项目代码 '{project.Code}' 已存在");
            }
        }

        existingProject.Code = project.Code;
        existingProject.Name = project.Name;
        existingProject.Unit = project.Unit;
        existingProject.DataType = project.DataType;
        existingProject.Category = project.Category;
        existingProject.MinValue = project.MinValue;
        existingProject.MaxValue = project.MaxValue;
        existingProject.CriticalLow = project.CriticalLow;
        existingProject.CriticalHigh = project.CriticalHigh;
        existingProject.IsActive = project.IsActive;

        await _context.SaveChangesAsync();
        return existingProject;
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        var project = await _context.Projects
            .Include(p => p.ReferenceRanges)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (project == null)
            return false;

        // 使用事务确保数据一致性
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. 删除或更新引用该项目的自动审核规则
            var autoReviewRules = await _context.AutoReviewRules
                .Where(r => r.ProjectId == id)
                .ToListAsync();
            
            if (autoReviewRules.Any())
            {
                // 将 ProjectId 设置为 null（如果允许）或删除规则
                foreach (var rule in autoReviewRules)
                {
                    rule.ProjectId = null; // 如果 ProjectId 允许为 null
                    // 或者删除规则：_context.AutoReviewRules.Remove(rule);
                }
            }

            // 2. 删除项目参考范围
            if (project.ReferenceRanges.Any())
            {
                _context.ProjectReferenceRanges.RemoveRange(project.ReferenceRanges);
            }

            // 3. 删除项目方法关联
            var projectMethods = await _context.ProjectMethods
                .Where(pm => pm.ProjectId == id)
                .ToListAsync();
            if (projectMethods.Any())
            {
                _context.ProjectMethods.RemoveRange(projectMethods);
            }

            // 4. 删除套餐项目关联
            var packageProjects = await _context.PackageProjects
                .Where(pp => pp.ProjectId == id)
                .ToListAsync();
            if (packageProjects.Any())
            {
                _context.PackageProjects.RemoveRange(packageProjects);
            }

            // 5. 删除试剂项目关联
            var reagentProjects = await _context.ReagentProjects
                .Where(rp => rp.ProjectId == id)
                .ToListAsync();
            if (reagentProjects.Any())
            {
                _context.ReagentProjects.RemoveRange(reagentProjects);
            }

            // 6. 删除仪器项目关联
            var instrumentProjects = await _context.InstrumentProjects
                .Where(ip => ip.ProjectId == id)
                .ToListAsync();
            if (instrumentProjects.Any())
            {
                _context.InstrumentProjects.RemoveRange(instrumentProjects);
            }

            // 7. 软删除项目（设置 IsActive = false）
            project.IsActive = false;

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

    public async Task<List<ProjectPackage>> GetAllPackagesAsync()
    {
        return await _context.ProjectPackages
            .Where(p => p.IsActive)
            .Include(p => p.PackageProjects)
                .ThenInclude(pp => pp.Project)
            .ToListAsync();
    }

    public async Task<ProjectPackage> CreatePackageAsync(ProjectPackage package, List<int> projectIds)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            package.CreatedAt = DateTime.UtcNow;
            _context.ProjectPackages.Add(package);
            await _context.SaveChangesAsync();

            int sortOrder = 1;
            foreach (var projectId in projectIds)
            {
                var packageProject = new PackageProject
                {
                    PackageId = package.Id,
                    ProjectId = projectId,
                    SortOrder = sortOrder++
                };
                _context.PackageProjects.Add(packageProject);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return package;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<ProjectReferenceRange>> GetReferenceRangesAsync(int projectId)
    {
        return await _context.ProjectReferenceRanges
            .Where(r => r.ProjectId == projectId)
            .ToListAsync();
    }

    public async Task<ProjectReferenceRange> AddReferenceRangeAsync(ProjectReferenceRange range)
    {
        _context.ProjectReferenceRanges.Add(range);
        await _context.SaveChangesAsync();
        return range;
    }
}

