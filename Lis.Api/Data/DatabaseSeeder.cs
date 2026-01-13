using Lis.Api.Models;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lis.Api.Data;

public static class DatabaseSeeder
{
    /// <summary>
    /// 确保 DateTime 为 UTC 类型（PostgreSQL 要求）
    /// </summary>
    private static DateTime ToUtc(DateTime dateTime)
    {
        if (dateTime.Kind == DateTimeKind.Utc)
            return dateTime;
        if (dateTime.Kind == DateTimeKind.Unspecified)
            return DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
        return dateTime.ToUniversalTime();
    }

    public static async Task SeedAsync(LisDbContext context, ILogger? logger = null)
    {
        logger?.LogInformation("开始数据库种子数据初始化...");
        
        // 创建角色（如果不存在）
        var roles = new List<Role>();
        if (!context.Roles.Any())
        {
            roles = new List<Role>
        {
            new Role { Name = "检验医师", Description = "系统检验医师，拥有所有权限" },
            new Role { Name = "检验医师", Description = "检验医师，负责结果审核和报告" },
            new Role { Name = "技术员", Description = "技术员，负责样本检测和结果录入" },
            new Role { Name = "采样员", Description = "采样员，负责样本采集和登记" },
            new Role { Name = "审核员", Description = "审核员，负责结果审核" },
            new Role { Name = "报告员", Description = "报告员，负责报告生成和发布" }
        };

        context.Roles.AddRange(roles);
        await context.SaveChangesAsync();
        }
        else
        {
            roles = context.Roles.ToList();
        }

        // 创建权限（如果不存在）
        if (!context.Permissions.Any())
        {
        var permissions = new[]
        {
            new Permission { Name = "审核生化项目", Resource = "Project", Description = "允许审核生化类检验项目" },
            new Permission { Name = "审核免疫项目", Resource = "Project", Description = "允许审核免疫类检验项目" },
            new Permission { Name = "审核微生物项目", Resource = "Project", Description = "允许审核微生物类检验项目" },
            new Permission { Name = "审核血常规项目", Resource = "Project", Description = "允许审核血常规类检验项目" }
        };

        context.Permissions.AddRange(permissions);
        await context.SaveChangesAsync();
        }

        // 创建用户（如果不存在）
        var users = new List<User>();
        if (!context.Users.Any())
        {
            var adminRole = roles.FirstOrDefault(r => r.Name == "检验医师");
            var doctorRole = roles.FirstOrDefault(r => r.Name == "检验医师");
            var techRole = roles.FirstOrDefault(r => r.Name == "技术员");
            var collectorRole = roles.FirstOrDefault(r => r.Name == "采样员");
            var reviewerRole = roles.FirstOrDefault(r => r.Name == "审核员");
            var reporterRole = roles.FirstOrDefault(r => r.Name == "报告员");

            users = new List<User>
            {
                new User
        {
            Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            RealName = "系统检验医师",
                    RoleId = adminRole?.Id ?? 1,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "doctor01",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    RealName = "张医生",
                    RoleId = doctorRole?.Id ?? 2,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "tech01",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    RealName = "李技术员",
                    RoleId = techRole?.Id ?? 3,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "collector01",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    RealName = "王采样员",
                    RoleId = collectorRole?.Id ?? 4,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "reviewer01",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    RealName = "赵审核员",
                    RoleId = reviewerRole?.Id ?? 5,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "reporter01",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    RealName = "钱报告员",
                    RoleId = reporterRole?.Id ?? 6,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Users.AddRange(users);
            await context.SaveChangesAsync();
        }
        else
        {
            users = context.Users.ToList();
        }

        // 创建标本类型（如果不存在）
        var specimenTypes = new List<SpecimenType>();
        if (!context.SpecimenTypes.Any())
        {
            specimenTypes = new List<SpecimenType>
            {
                new SpecimenType
                {
                    Code = "WB",
                    Name = "全血",
                    Category = "血液",
                    StorageTemperature = 4,
                    StorageHours = 24,
                    CollectionInstructions = "使用EDTA抗凝管采集，充分混匀",
                    StorageInstructions = "2-8°C保存，24小时内检测",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new SpecimenType
                {
                    Code = "SER",
                    Name = "血清",
                    Category = "血液",
                    StorageTemperature = 4,
                    StorageHours = 72,
                    CollectionInstructions = "使用促凝管采集，静置30分钟后离心",
                    StorageInstructions = "2-8°C保存，72小时内检测",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new SpecimenType
                {
                    Code = "PLA",
                    Name = "血浆",
                    Category = "血液",
                    StorageTemperature = 4,
                    StorageHours = 48,
                    CollectionInstructions = "使用抗凝管采集，充分混匀后离心",
                    StorageInstructions = "2-8°C保存，48小时内检测",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new SpecimenType
                {
                    Code = "UR",
                    Name = "尿液",
                    Category = "体液",
                    StorageTemperature = 4,
                    StorageHours = 2,
                    CollectionInstructions = "采集晨尿中段，避免污染",
                    StorageInstructions = "2-8°C保存，2小时内检测",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new SpecimenType
                {
                    Code = "ST",
                    Name = "粪便",
                    Category = "体液",
                    StorageTemperature = 4,
                    StorageHours = 24,
                    CollectionInstructions = "采集新鲜标本，避免混入尿液",
                    StorageInstructions = "2-8°C保存，24小时内检测",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.SpecimenTypes.AddRange(specimenTypes);
            await context.SaveChangesAsync();
        }
        else
        {
            specimenTypes = context.SpecimenTypes.ToList();
        }

        // 创建检验项目（如果不存在或数量少于10个，则重新初始化）
        var projects = new List<Project>();
        var existingProjectsCount = await context.Projects.CountAsync();
        logger?.LogInformation("当前检验项目数量: {Count}", existingProjectsCount);
        
        if (existingProjectsCount == 0 || existingProjectsCount < 50)
        {
            // 如果项目数量少于50个，先清空再重新添加（确保数据完整）
            if (existingProjectsCount > 0)
            {
                logger?.LogInformation("清空现有项目数据及相关引用数据...");
                
                // 先删除所有引用 Projects 的表数据（按依赖顺序）
                // 1. 删除自动审核规则（引用 ProjectId，可为空）
                var autoReviewRules = await context.AutoReviewRules.Where(r => r.ProjectId != null).ToListAsync();
                if (autoReviewRules.Any())
                {
                    context.AutoReviewRules.RemoveRange(autoReviewRules);
                    logger?.LogInformation("删除 {Count} 条自动审核规则", autoReviewRules.Count);
                }
                
                // 2. 删除检验方法
                var existingTestMethods = await context.TestMethods.ToListAsync();
                if (existingTestMethods.Any())
                {
                    context.TestMethods.RemoveRange(existingTestMethods);
                    logger?.LogInformation("删除 {Count} 条检验方法", existingTestMethods.Count);
                }
                
                // 3. 删除申请单项目关联
                var testRequestProjects = await context.TestRequestProjects.ToListAsync();
                if (testRequestProjects.Any())
                {
                    context.TestRequestProjects.RemoveRange(testRequestProjects);
                    logger?.LogInformation("删除 {Count} 条申请单项目关联", testRequestProjects.Count);
                }
                
                // 4. 删除试剂项目关联
                var reagentProjects = await context.ReagentProjects.ToListAsync();
                if (reagentProjects.Any())
                {
                    context.ReagentProjects.RemoveRange(reagentProjects);
                    logger?.LogInformation("删除 {Count} 条试剂项目关联", reagentProjects.Count);
                }
                
                // 5. 删除质量控制数据
                var qualityControlData = await context.QualityControlData.ToListAsync();
                if (qualityControlData.Any())
                {
                    context.QualityControlData.RemoveRange(qualityControlData);
                    logger?.LogInformation("删除 {Count} 条质量控制数据", qualityControlData.Count);
                }
                
                // 6. 删除质量控制规则
                var qualityControlRules = await context.QualityControlRules.ToListAsync();
                if (qualityControlRules.Any())
                {
                    context.QualityControlRules.RemoveRange(qualityControlRules);
                    logger?.LogInformation("删除 {Count} 条质量控制规则", qualityControlRules.Count);
                }
                
                // 7. 删除仪器项目关联
                var instrumentProjects = await context.InstrumentProjects.ToListAsync();
                if (instrumentProjects.Any())
                {
                    context.InstrumentProjects.RemoveRange(instrumentProjects);
                    logger?.LogInformation("删除 {Count} 条仪器项目关联", instrumentProjects.Count);
                }
                
                // 8. 删除项目参考范围
                var projectReferenceRanges = await context.ProjectReferenceRanges.ToListAsync();
                if (projectReferenceRanges.Any())
                {
                    context.ProjectReferenceRanges.RemoveRange(projectReferenceRanges);
                    logger?.LogInformation("删除 {Count} 条项目参考范围", projectReferenceRanges.Count);
                }
                
                // 9. 删除套餐项目关联
                var packageProjects = await context.PackageProjects.ToListAsync();
                if (packageProjects.Any())
                {
                    context.PackageProjects.RemoveRange(packageProjects);
                    logger?.LogInformation("删除 {Count} 条套餐项目关联", packageProjects.Count);
                }
                
                // 10. 删除样本项目关联
                var sampleProjects = await context.SampleProjects.ToListAsync();
                if (sampleProjects.Any())
                {
                    context.SampleProjects.RemoveRange(sampleProjects);
                    logger?.LogInformation("删除 {Count} 条样本项目关联", sampleProjects.Count);
                }
                
                // 11. 删除检验结果
                var testResults = await context.TestResults.ToListAsync();
                if (testResults.Any())
                {
                    context.TestResults.RemoveRange(testResults);
                    logger?.LogInformation("删除 {Count} 条检验结果", testResults.Count);
                }
                
                // 保存所有删除操作
                await context.SaveChangesAsync();
                
                // 最后删除项目本身
                context.Projects.RemoveRange(context.Projects);
                await context.SaveChangesAsync();
                logger?.LogInformation("已清空所有项目数据");
            }

            // 创建完整的检验项目列表
            projects = new List<Project>
            {
                // ========== 血常规项目 ==========
                new Project { Code = "WBC", Name = "白细胞计数", Unit = "×10^9/L", DataType = "数值", Category = "血常规", MinValue = 4.0m, MaxValue = 10.0m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "RBC", Name = "红细胞计数", Unit = "×10^12/L", DataType = "数值", Category = "血常规", MinValue = 4.0m, MaxValue = 5.5m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "HGB", Name = "血红蛋白", Unit = "g/L", DataType = "数值", Category = "血常规", MinValue = 120m, MaxValue = 160m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "HCT", Name = "红细胞压积", Unit = "%", DataType = "数值", Category = "血常规", MinValue = 40m, MaxValue = 50m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "MCV", Name = "平均红细胞体积", Unit = "fL", DataType = "数值", Category = "血常规", MinValue = 80m, MaxValue = 100m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "MCH", Name = "平均血红蛋白量", Unit = "pg", DataType = "数值", Category = "血常规", MinValue = 27m, MaxValue = 34m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "MCHC", Name = "平均血红蛋白浓度", Unit = "g/L", DataType = "数值", Category = "血常规", MinValue = 320m, MaxValue = 360m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "PLT", Name = "血小板计数", Unit = "×10^9/L", DataType = "数值", Category = "血常规", MinValue = 100m, MaxValue = 300m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "NEUT", Name = "中性粒细胞百分比", Unit = "%", DataType = "数值", Category = "血常规", MinValue = 50m, MaxValue = 70m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "LYMPH", Name = "淋巴细胞百分比", Unit = "%", DataType = "数值", Category = "血常规", MinValue = 20m, MaxValue = 40m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "MONO", Name = "单核细胞百分比", Unit = "%", DataType = "数值", Category = "血常规", MinValue = 3m, MaxValue = 8m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "EOS", Name = "嗜酸性粒细胞百分比", Unit = "%", DataType = "数值", Category = "血常规", MinValue = 0.5m, MaxValue = 5m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "BASO", Name = "嗜碱性粒细胞百分比", Unit = "%", DataType = "数值", Category = "血常规", MinValue = 0m, MaxValue = 1m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                
                // ========== 尿常规项目 ==========
                new Project { Code = "UR-LEU", Name = "白细胞", Unit = "/μL", DataType = "数值", Category = "尿常规", MinValue = 0m, MaxValue = 25m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "UR-NIT", Name = "亚硝酸盐", Unit = "", DataType = "选项", Category = "尿常规", IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "UR-PRO", Name = "蛋白质", Unit = "g/L", DataType = "数值", Category = "尿常规", MinValue = 0m, MaxValue = 0.15m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "UR-PH", Name = "酸碱度", Unit = "", DataType = "数值", Category = "尿常规", MinValue = 5m, MaxValue = 7m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "UR-BLD", Name = "隐血", Unit = "/μL", DataType = "数值", Category = "尿常规", MinValue = 0m, MaxValue = 10m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "UR-SG", Name = "比重", Unit = "", DataType = "数值", Category = "尿常规", MinValue = 1.005m, MaxValue = 1.030m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "UR-KET", Name = "酮体", Unit = "mmol/L", DataType = "数值", Category = "尿常规", MinValue = 0m, MaxValue = 0.5m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "UR-BIL", Name = "胆红素", Unit = "μmol/L", DataType = "数值", Category = "尿常规", MinValue = 0m, MaxValue = 8.5m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "UR-GLU", Name = "葡萄糖", Unit = "mmol/L", DataType = "数值", Category = "尿常规", MinValue = 0m, MaxValue = 0.8m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "UR-URO", Name = "尿胆原", Unit = "μmol/L", DataType = "数值", Category = "尿常规", MinValue = 0m, MaxValue = 16m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                
                // ========== 肝功能项目 ==========
                new Project { Code = "ALT", Name = "丙氨酸氨基转移酶", Unit = "U/L", DataType = "数值", Category = "肝功能", MinValue = 0m, MaxValue = 40m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "AST", Name = "天门冬氨酸氨基转移酶", Unit = "U/L", DataType = "数值", Category = "肝功能", MinValue = 0m, MaxValue = 40m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "TBIL", Name = "总胆红素", Unit = "μmol/L", DataType = "数值", Category = "肝功能", MinValue = 3.4m, MaxValue = 20.5m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "DBIL", Name = "直接胆红素", Unit = "μmol/L", DataType = "数值", Category = "肝功能", MinValue = 0m, MaxValue = 6.8m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "IBIL", Name = "间接胆红素", Unit = "μmol/L", DataType = "数值", Category = "肝功能", MinValue = 1.7m, MaxValue = 13.7m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "TP", Name = "总蛋白", Unit = "g/L", DataType = "数值", Category = "肝功能", MinValue = 60m, MaxValue = 80m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "ALB", Name = "白蛋白", Unit = "g/L", DataType = "数值", Category = "肝功能", MinValue = 35m, MaxValue = 55m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "GLB", Name = "球蛋白", Unit = "g/L", DataType = "数值", Category = "肝功能", MinValue = 20m, MaxValue = 30m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "A/G", Name = "白球比", Unit = "", DataType = "数值", Category = "肝功能", MinValue = 1.2m, MaxValue = 2.5m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "ALP", Name = "碱性磷酸酶", Unit = "U/L", DataType = "数值", Category = "肝功能", MinValue = 40m, MaxValue = 150m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "GGT", Name = "γ-谷氨酰转肽酶", Unit = "U/L", DataType = "数值", Category = "肝功能", MinValue = 0m, MaxValue = 50m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                
                // ========== 肾功能项目 ==========
                new Project { Code = "BUN", Name = "尿素氮", Unit = "mmol/L", DataType = "数值", Category = "肾功能", MinValue = 2.9m, MaxValue = 7.1m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "CREA", Name = "肌酐", Unit = "μmol/L", DataType = "数值", Category = "肾功能", MinValue = 44m, MaxValue = 133m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "UA", Name = "尿酸", Unit = "μmol/L", DataType = "数值", Category = "肾功能", MinValue = 150m, MaxValue = 420m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "CO2", Name = "二氧化碳", Unit = "mmol/L", DataType = "数值", Category = "肾功能", MinValue = 22m, MaxValue = 29m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "CYSC", Name = "胱抑素C", Unit = "mg/L", DataType = "数值", Category = "肾功能", MinValue = 0.6m, MaxValue = 1.03m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                
                // ========== 血脂三项 ==========
                new Project { Code = "TC", Name = "总胆固醇", Unit = "mmol/L", DataType = "数值", Category = "血脂三项", MinValue = 3.1m, MaxValue = 5.7m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "TG", Name = "甘油三酯", Unit = "mmol/L", DataType = "数值", Category = "血脂三项", MinValue = 0.45m, MaxValue = 1.7m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "HDL-C", Name = "高密度脂蛋白胆固醇", Unit = "mmol/L", DataType = "数值", Category = "血脂三项", MinValue = 1.03m, MaxValue = 1.55m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                
                // ========== 凝血五项 ==========
                new Project { Code = "PT", Name = "凝血酶原时间", Unit = "秒", DataType = "数值", Category = "凝血五项", MinValue = 11m, MaxValue = 13m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "APTT", Name = "活化部分凝血活酶时间", Unit = "秒", DataType = "数值", Category = "凝血五项", MinValue = 25m, MaxValue = 35m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "TT", Name = "凝血酶时间", Unit = "秒", DataType = "数值", Category = "凝血五项", MinValue = 14m, MaxValue = 21m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "FIB", Name = "纤维蛋白原", Unit = "g/L", DataType = "数值", Category = "凝血五项", MinValue = 2m, MaxValue = 4m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "D-Dimer", Name = "D-二聚体", Unit = "mg/L", DataType = "数值", Category = "凝血五项", MinValue = 0m, MaxValue = 0.5m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                
                // ========== 其他项目 ==========
                new Project { Code = "HbA1c", Name = "糖化血红蛋白", Unit = "%", DataType = "数值", Category = "生化", MinValue = 4m, MaxValue = 6m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "AMY", Name = "血清淀粉酶", Unit = "U/L", DataType = "数值", Category = "生化", MinValue = 0m, MaxValue = 220m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "LPS", Name = "血清脂肪酶", Unit = "U/L", DataType = "数值", Category = "生化", MinValue = 0m, MaxValue = 190m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "CRP", Name = "C反应蛋白", Unit = "mg/L", DataType = "数值", Category = "生化", MinValue = 0m, MaxValue = 3m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "FBG", Name = "空腹血糖", Unit = "mmol/L", DataType = "数值", Category = "生化", MinValue = 3.9m, MaxValue = 6.1m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                
                // ========== 甲功4项 ==========
                new Project { Code = "T3", Name = "三碘甲状腺原氨酸", Unit = "nmol/L", DataType = "数值", Category = "甲功4项", MinValue = 1.3m, MaxValue = 3.1m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "T4", Name = "甲状腺素", Unit = "nmol/L", DataType = "数值", Category = "甲功4项", MinValue = 66m, MaxValue = 181m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "FT3", Name = "游离三碘甲状腺原氨酸", Unit = "pmol/L", DataType = "数值", Category = "甲功4项", MinValue = 3.1m, MaxValue = 6.8m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "FT4", Name = "游离甲状腺素", Unit = "pmol/L", DataType = "数值", Category = "甲功4项", MinValue = 12m, MaxValue = 22m, IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                
                // ========== 乙肝五项 ==========
                new Project { Code = "HBsAg", Name = "乙肝表面抗原", Unit = "", DataType = "选项", Category = "乙肝两对半", IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "HBsAb", Name = "乙肝表面抗体", Unit = "", DataType = "选项", Category = "乙肝两对半", IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "HBeAg", Name = "乙肝e抗原", Unit = "", DataType = "选项", Category = "乙肝两对半", IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "HBeAb", Name = "乙肝e抗体", Unit = "", DataType = "选项", Category = "乙肝两对半", IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                new Project { Code = "HBcAb", Name = "乙肝核心抗体", Unit = "", DataType = "选项", Category = "乙肝两对半", IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
                
                // ========== 其他 ==========
                new Project { Code = "HCV-Ab", Name = "丙肝抗体", Unit = "", DataType = "选项", Category = "免疫", IsActive = true, CreatedAt = ToUtc(DateTime.UtcNow) },
            };

            context.Projects.AddRange(projects);
            await context.SaveChangesAsync();
            logger?.LogInformation("成功创建 {Count} 个检验项目", projects.Count);
            // 重新加载以确保ID已分配
            projects = await context.Projects.ToListAsync();
        }
        else
        {
            logger?.LogInformation("检验项目已存在，跳过创建");
            projects = await context.Projects.ToListAsync();
        }

        // 创建检验方法（如果不存在）
        var testMethods = new List<TestMethod>();
        if (!context.TestMethods.Any())
        {
            testMethods = new List<TestMethod>
            {
                new TestMethod
                {
                    Code = "ENZ",
                    Name = "酶法",
                    Category = "生化",
                    Principle = "酶促反应",
                    Description = "利用酶的催化作用进行检测",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new TestMethod
                {
                    Code = "IMM",
                    Name = "免疫比浊法",
                    Category = "免疫",
                    Principle = "抗原抗体反应",
                    Description = "利用抗原抗体反应产生浊度变化进行检测",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new TestMethod
                {
                    Code = "ELISA",
                    Name = "酶联免疫吸附法",
                    Category = "免疫",
                    Principle = "酶标记免疫反应",
                    Description = "利用酶标记的抗原或抗体进行检测",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new TestMethod
                {
                    Code = "PCR",
                    Name = "聚合酶链反应",
                    Category = "分子",
                    Principle = "DNA扩增",
                    Description = "利用PCR技术扩增DNA片段进行检测",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new TestMethod
                {
                    Code = "FBC",
                    Name = "流式细胞术",
                    Category = "血常规",
                    Principle = "流式细胞分析",
                    Description = "利用流式细胞仪进行细胞计数和分类",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
                }
            };

            context.TestMethods.AddRange(testMethods);
            await context.SaveChangesAsync();
        }
        else
        {
            testMethods = context.TestMethods.ToList();
        }

        // 创建项目方法关联（如果不存在）
        if (!context.ProjectMethods.Any() && projects.Any() && testMethods.Any())
        {
            var projectMethods = new List<ProjectMethod>();
            foreach (var project in projects)
            {
                TestMethod? method = null;
                if (project.Category == "生化")
                    method = testMethods.FirstOrDefault(m => m.Code == "ENZ");
                else if (project.Category == "乙肝两对半")
                    method = testMethods.FirstOrDefault(m => m.Code == "IMM");
                else if (project.Category == "血常规")
                    method = testMethods.FirstOrDefault(m => m.Code == "FBC");

                if (method != null)
                {
                    projectMethods.Add(new ProjectMethod
                    {
                        ProjectId = project.Id,
                        TestMethodId = method.Id,
                        IsDefault = true
                    });
                }
            }

            if (projectMethods.Any())
            {
                context.ProjectMethods.AddRange(projectMethods);
        await context.SaveChangesAsync();
    }
}

        // 创建仪器（如果不存在）
        var instruments = new List<Instrument>();
        if (!context.Instruments.Any())
        {
            instruments = new List<Instrument>
            {
                new Instrument
                {
                    Code = "AUTO-001",
                    Name = "全自动生化分析仪",
                    Manufacturer = "罗氏",
                    Model = "Cobas 8000",
                    Protocol = "ASTM",
                    IpAddress = "192.168.1.100",
                    Port = 8080,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Instrument
                {
                    Code = "AUTO-002",
                    Name = "全自动血球分析仪",
                    Manufacturer = "希森美康",
                    Model = "XN-1000",
                    Protocol = "HL7",
                    IpAddress = "192.168.1.101",
                    Port = 8080,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Instrument
                {
                    Code = "AUTO-003",
                    Name = "全自动免疫分析仪",
                    Manufacturer = "雅培",
                    Model = "Architect i2000",
                    Protocol = "ASTM",
                    IpAddress = "192.168.1.102",
                    Port = 8080,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Instruments.AddRange(instruments);
            await context.SaveChangesAsync();
        }
        else
        {
            instruments = context.Instruments.ToList();
        }

        // 创建试剂（如果不存在）
        if (!context.Reagents.Any())
        {
            var reagents = new List<Reagent>
            {
                new Reagent
                {
                    Code = "R-GLU-001",
                    Name = "葡萄糖检测试剂",
                    Manufacturer = "罗氏",
                    LotNumber = "LOT20240101",
                    ProductionDate = ToUtc(DateTime.UtcNow.AddMonths(-6)),
                    ExpiryDate = ToUtc(DateTime.UtcNow.AddMonths(6)),
                    Quantity = 100,
                    Unit = "盒",
                    MinStock = 20,
                    Status = ReagentStatus.Normal,
                    CreatedAt = DateTime.UtcNow
                },
                new Reagent
                {
                    Code = "R-ALT-001",
                    Name = "ALT检测试剂",
                    Manufacturer = "罗氏",
                    LotNumber = "LOT20240102",
                    ProductionDate = ToUtc(DateTime.UtcNow.AddMonths(-5)),
                    ExpiryDate = ToUtc(DateTime.UtcNow.AddMonths(7)),
                    Quantity = 80,
                    Unit = "盒",
                    MinStock = 20,
                    Status = ReagentStatus.Normal,
                    CreatedAt = DateTime.UtcNow
                },
                new Reagent
                {
                    Code = "R-WBC-001",
                    Name = "血球分析试剂",
                    Manufacturer = "希森美康",
                    LotNumber = "LOT20240103",
                    ProductionDate = ToUtc(DateTime.UtcNow.AddMonths(-4)),
                    ExpiryDate = ToUtc(DateTime.UtcNow.AddMonths(8)),
                    Quantity = 15,
                    Unit = "盒",
                    MinStock = 20,
                    Status = ReagentStatus.LowStock,
                    CreatedAt = DateTime.UtcNow
                },
                new Reagent
                {
                    Code = "R-HBsAg-001",
                    Name = "HBsAg检测试剂",
                    Manufacturer = "雅培",
                    LotNumber = "LOT20231201",
                    ProductionDate = ToUtc(DateTime.UtcNow.AddMonths(-12)),
                    ExpiryDate = ToUtc(DateTime.UtcNow.AddDays(-10)),
                    Quantity = 50,
                    Unit = "盒",
                    MinStock = 20,
                    Status = ReagentStatus.Expired,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Reagents.AddRange(reagents);
            await context.SaveChangesAsync();
        }
    }
}
