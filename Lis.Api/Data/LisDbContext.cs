using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Data;

public class LisDbContext : DbContext
{
    public LisDbContext(DbContextOptions<LisDbContext> options) : base(options)
    {
    }

    // 用户与权限
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
    public DbSet<UserPermission> UserPermissions { get; set; }

    // 样本管理
    public DbSet<Sample> Samples { get; set; }
    public DbSet<SampleProject> SampleProjects { get; set; }
    public DbSet<SampleTracking> SampleTrackings { get; set; }

    // 检验项目
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectReferenceRange> ProjectReferenceRanges { get; set; }
    public DbSet<ProjectPackage> ProjectPackages { get; set; }
    public DbSet<PackageProject> PackageProjects { get; set; }

    // 检验结果
    public DbSet<TestResult> TestResults { get; set; }
    public DbSet<ResultHistory> ResultHistories { get; set; }
    public DbSet<CriticalValue> CriticalValues { get; set; }

    // 报告
    public DbSet<Report> Reports { get; set; }
    public DbSet<ReportResult> ReportResults { get; set; }

    // 质量控制
    public DbSet<QualityControlData> QualityControlData { get; set; }
    public DbSet<QualityControlRule> QualityControlRules { get; set; }

    // 试剂与耗材
    public DbSet<Reagent> Reagents { get; set; }
    public DbSet<ReagentProject> ReagentProjects { get; set; }
    public DbSet<ReagentUsage> ReagentUsages { get; set; }

    // 仪器
    public DbSet<Instrument> Instruments { get; set; }
    public DbSet<InstrumentProject> InstrumentProjects { get; set; }
    public DbSet<InstrumentMaintenance> InstrumentMaintenances { get; set; }

    // 检验申请
    public DbSet<TestRequest> TestRequests { get; set; }
    public DbSet<TestRequestProject> TestRequestProjects { get; set; }

    // 标本类型
    public DbSet<SpecimenType> SpecimenTypes { get; set; }

    // 检验方法
    public DbSet<TestMethod> TestMethods { get; set; }
    public DbSet<ProjectMethod> ProjectMethods { get; set; }

    // 自动审核规则
    public DbSet<AutoReviewRule> AutoReviewRules { get; set; }

    // 系统配置
    public DbSet<SystemConfig> SystemConfigs { get; set; }

    // 审计日志
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 配置索引
        modelBuilder.Entity<Sample>()
            .HasIndex(s => s.Barcode)
            .IsUnique();

        modelBuilder.Entity<Project>()
            .HasIndex(p => p.Code)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<Report>()
            .HasIndex(r => r.ReportNo)
            .IsUnique();

        // 配置枚举转换
        modelBuilder.Entity<Sample>()
            .Property(s => s.Status)
            .HasConversion<int>();

        modelBuilder.Entity<TestResult>()
            .Property(r => r.Status)
            .HasConversion<int>();

        modelBuilder.Entity<Report>()
            .Property(r => r.Status)
            .HasConversion<int>();

        modelBuilder.Entity<QualityControlData>()
            .Property(q => q.Status)
            .HasConversion<int>();

        modelBuilder.Entity<CriticalValue>()
            .Property(c => c.Status)
            .HasConversion<int>();

        modelBuilder.Entity<Reagent>()
            .Property(r => r.Status)
            .HasConversion<int>();

        // 配置关系
        modelBuilder.Entity<RolePermission>()
            .HasIndex(rp => new { rp.RoleId, rp.PermissionId })
            .IsUnique();

        modelBuilder.Entity<UserPermission>()
            .HasIndex(up => new { up.UserId, up.PermissionId })
            .IsUnique();

        modelBuilder.Entity<PackageProject>()
            .HasIndex(pp => new { pp.PackageId, pp.ProjectId })
            .IsUnique();

        modelBuilder.Entity<ReagentProject>()
            .HasIndex(rp => new { rp.ReagentId, rp.ProjectId })
            .IsUnique();

        modelBuilder.Entity<InstrumentProject>()
            .HasIndex(ip => new { ip.InstrumentId, ip.ProjectId })
            .IsUnique();

        modelBuilder.Entity<TestRequest>()
            .HasIndex(tr => tr.RequestNo)
            .IsUnique();

        modelBuilder.Entity<SpecimenType>()
            .HasIndex(st => st.Code)
            .IsUnique();

        modelBuilder.Entity<TestMethod>()
            .HasIndex(tm => tm.Code)
            .IsUnique();

        modelBuilder.Entity<SystemConfig>()
            .HasIndex(sc => sc.ConfigKey)
            .IsUnique();

        modelBuilder.Entity<TestRequestProject>()
            .HasIndex(trp => new { trp.TestRequestId, trp.ProjectId })
            .IsUnique();

        modelBuilder.Entity<ProjectMethod>()
            .HasIndex(pm => new { pm.ProjectId, pm.TestMethodId })
            .IsUnique();

        // 配置枚举转换
        modelBuilder.Entity<TestRequest>()
            .Property(tr => tr.Status)
            .HasConversion<int>();

        modelBuilder.Entity<InstrumentMaintenance>()
            .Property(im => im.Status)
            .HasConversion<int>();
    }
}

