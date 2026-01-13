using Lis.Api.Data;
using Lis.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;

namespace Lis.Api.Services;

public class ReportService : IReportService
{
    private readonly LisDbContext _context;

    public ReportService(LisDbContext context)
    {
        _context = context;
    }

    public async Task<List<Report>> GetAllReportsAsync()
    {
        return await _context.Reports
            .Include(r => r.Sample)
            .Include(r => r.Reporter)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<Report?> GetReportByIdAsync(int id)
    {
        return await _context.Reports
            .Include(r => r.Sample)
            .Include(r => r.ReportResults)
                .ThenInclude(rr => rr.Result)
                    .ThenInclude(tr => tr.Project)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Report?> GetReportBySampleIdAsync(int sampleId)
    {
        return await _context.Reports
            .Include(r => r.ReportResults)
                .ThenInclude(rr => rr.Result)
            .FirstOrDefaultAsync(r => r.SampleId == sampleId);
    }

    public async Task<Report> GenerateReportAsync(int sampleId, string reportType)
    {
        var sample = await _context.Samples
            .Include(s => s.TestResults)
                .ThenInclude(tr => tr.Project)
            .Include(s => s.TestResults)
                .ThenInclude(tr => tr.FirstReviewer)
                    .ThenInclude(r => r.Role)
            .Include(s => s.TestResults)
                .ThenInclude(tr => tr.SecondReviewer)
                    .ThenInclude(r => r.Role)
            .Include(s => s.TestResults)
                .ThenInclude(tr => tr.FinalReviewer)
                    .ThenInclude(r => r.Role)
            .Include(s => s.TestRequest)
            .Include(s => s.SpecimenType)
            .FirstOrDefaultAsync(s => s.Id == sampleId);

        if (sample == null)
            throw new KeyNotFoundException("Sample not found");

        // 获取已报告的结果（如果没有已报告的结果，使用所有结果）
        var reportedResults = sample.TestResults
            .Where(tr => tr.Status == ResultStatus.Reported)
            .ToList();

        // 如果没有已报告的结果，检查是否有已终审的结果
        if (!reportedResults.Any())
        {
            reportedResults = sample.TestResults
                .Where(tr => tr.Status == ResultStatus.FinalReviewed)
                .ToList();
        }
        
        // 如果还是没有，使用所有有结果值的记录
        if (!reportedResults.Any())
        {
            reportedResults = sample.TestResults
                .Where(tr => !string.IsNullOrEmpty(tr.ResultValue))
                .ToList();
        }

        if (!reportedResults.Any())
        {
            throw new InvalidOperationException("样本没有可用的检验结果，无法生成报告");
        }

        // 检查是否已有报告
        var existingReport = await _context.Reports
            .Include(r => r.ReportResults)
            .FirstOrDefaultAsync(r => r.SampleId == sampleId);
        
        Report report;
        if (existingReport != null)
        {
            // 如果已有报告，更新报告内容和关联结果
            report = existingReport;
            report.TemplatePath = $"/templates/{reportType}.html";
            
            // 删除旧的关联结果
            _context.ReportResults.RemoveRange(existingReport.ReportResults);
        }
        else
        {
            // 生成新的报告
            var reportNo = GenerateReportNo(sample);
            report = new Report
        {
                ReportNo = reportNo,
                SampleId = sampleId,
                ReportType = reportType,
            Status = ReportStatus.Generated,
            CreatedAt = DateTime.UtcNow
        };
            _context.Reports.Add(report);
        }

        await _context.SaveChangesAsync();

        // 关联结果
        foreach (var result in reportedResults)
        {
            var reportResult = new ReportResult
            {
                ReportId = report.Id,
                ResultId = result.Id
            };
            _context.ReportResults.Add(reportResult);
        }

        // 生成报告内容（无论新旧报告都重新生成）
        report.ReportContent = await GenerateReportContentAsync(sample, reportedResults);

        await _context.SaveChangesAsync();
        return report;
    }

    public async Task<bool> PublishReportAsync(int id)
    {
        var report = await _context.Reports.FindAsync(id);
        if (report == null)
            return false;

        report.Status = ReportStatus.Published;
        report.ReportTime = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PrintReportAsync(int id, string location)
    {
        var report = await _context.Reports.FindAsync(id);
        if (report == null)
            return false;

        report.Status = ReportStatus.Printed;
        report.PrintTime = DateTime.UtcNow;
        report.PrintLocation = location;
        await _context.SaveChangesAsync();
        return true;
    }

    private string GenerateReportNo(Sample sample)
    {
        var date = DateTime.UtcNow.ToString("yyyyMMdd");
        var random = new Random().Next(1000, 9999);
        return $"RPT-{date}-{random}";
    }

    private async Task<string> GenerateReportContentAsync(Sample sample, List<TestResult> results)
    {
        // 暂时不使用模板配置，统一使用新的报告格式
        // if (template != null && !string.IsNullOrEmpty(template.TemplateConfig))
        // {
        //     return GenerateReportFromTemplate(sample, results, template);
        // }

        // 获取样本相关数据
        var hospitalName = "市人民医院"; // 可以从系统配置获取
        var patientId = sample.PatientId ?? "";
        var patientName = sample.PatientName ?? "";
        var gender = sample.Gender ?? "";
        var age = sample.Age ?? "";
        var department = sample.Department ?? sample.TestRequest?.Department ?? "";
        var bedNo = sample.BedNo ?? sample.TestRequest?.BedNo ?? "";
        var clinicalDiagnosis = sample.TestRequest?.ClinicalDiagnosis ?? "";
        var clinicalSymptoms = sample.TestRequest?.ClinicalSymptoms ?? "";
        var doctorName = sample.TestRequest?.DoctorName ?? "";
        var specimenType = sample.SpecimenType?.Name ?? "";
        var barcode = sample.Barcode ?? "";
        var sampleId = sample.Id.ToString();
        var collectionTime = sample.CollectionTime?.ToString("yyyy-MM-dd HH:mm") ?? "";
        var reportTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        // 按Category分组结果
        var groupedResults = results
            .Where(r => r.Project != null)
            .GroupBy(r => r.Project.Category ?? "未分类")
            .OrderBy(g => g.Key)
            .ToList();

        // 生成报告HTML内容（按照医院报告单格式）
        var htmlStart = $@"
<!DOCTYPE html>
            <html>
<head>
    <meta charset=""utf-8"">
    <title>{hospitalName}检验报告单</title>
    <style>
        body {{
            font-family: ""Microsoft YaHei"", ""SimSun"", Arial, sans-serif;
            margin: 0;
            padding: 20px;
            font-size: 12px;
        }}
        .header {{
            text-align: center;
            margin-bottom: 10px;
        }}
        .hospital-name {{
            font-size: 20px;
            font-weight: bold;
            margin-bottom: 5px;
        }}
        .report-title {{
            font-size: 16px;
            font-weight: bold;
            margin-bottom: 5px;
        }}
        .quality-note {{
            font-size: 10px;
            color: #666;
            margin-top: 5px;
        }}
        .patient-info {{
            display: flex;
            flex-wrap: wrap;
            margin-bottom: 7.5px;
            padding: 5px;
        }}
        .patient-info-item {{
            flex: 1;
            margin-right: 20px;
            margin-bottom: 4px;
        }}
        .patient-info-item:last-child {{
            margin-right: 0;
        }}
        .patient-info-row-3 {{
            display: flex;
            width: 100%;
            margin-bottom: 4px;
        }}
        .patient-info-item-full {{
            width: 100%;
            margin-bottom: 4px;
        }}
        .patient-info-row {{
            display: flex;
            width: 100%;
            margin-bottom: 4px;
        }}
        .patient-info-row-item {{
            flex: 1;
            margin-right: 20px;
        }}
        .patient-info-row-item:last-child {{
            margin-right: 0;
        }}
        .patient-info-label {{
            display: inline-block;
            width: 80px;
        }}
        .patient-info-value {{
            display: inline-block;
        }}
        .test-results-table {{
            width: 100%;
            border-collapse: collapse;
            margin-top: 10px;
            margin-bottom: 30px;
        }}
        .test-results-table th,
        .test-results-table td {{
            border: 1px solid #000;
            padding: 6px 4px;
            text-align: center;
            font-size: 12px;
        }}
        .test-results-table th {{
            background-color: #f0f0f0;
            font-weight: bold;
        }}
        .test-results-table .code-column {{
            width: 60px;
        }}
        .test-results-table .name-column {{
            width: 150px;
            text-align: left;
            padding-left: 8px;
        }}
        .test-results-table .result-column {{
            width: 100px;
        }}
        .test-results-table .unit-column {{
            width: 80px;
        }}
        .test-results-table .range-column {{
            width: 120px;
        }}
        .abnormal {{
            color: red;
            font-weight: bold;
        }}
        .abnormal-arrow {{
            color: red;
            font-size: 14px;
        }}
        .footer {{
            margin-top: 20px;
            padding-top: 10px;
            border-top: 1px solid #000;
            font-size: 11px;
            margin-bottom: 20px;
        }}
        .footer-row {{
            display: flex;
            justify-content: space-between;
            margin-bottom: 5px;
        }}
        .footer-item {{
            flex: 1;
        }}
        .disclaimer {{
            text-align: center;
            margin-top: 10px;
            font-weight: bold;
        }}
        .report-section {{
            page-break-after: always;
            margin-bottom: 20px;
        }}
        .report-section:last-child {{
            page-break-after: auto;
        }}
        @media print {{
            @page {{
                margin: 0.5cm;
                size: A4;
            }}
            body {{
                margin: 0;
                padding: 10px;
            }}
            .report-section {{
                page-break-inside: avoid;
            }}
        }}
        @media screen {{
            body {{
                margin: 0;
                padding: 20px;
            }}
        }}
    </style>
</head>
<body>";

        var contentBuilder = new StringBuilder();
        contentBuilder.Append(htmlStart);

        // 为每个Category生成一个报告单
        foreach (var categoryGroup in groupedResults)
        {
            var category = categoryGroup.Key;
            var categoryResults = categoryGroup.OrderBy(r => r.Project?.Name ?? "").ToList();
            var reportTitle = string.IsNullOrEmpty(category) ? "检验报告单" : $"{category}报告单";

            // 生成报告单标题和患者信息
            contentBuilder.Append($@"
    <div class=""report-section"">
        <div class=""header"">
            <div class=""hospital-name"">{hospitalName}</div>
            <div class=""report-title"">{reportTitle}</div>
            <div class=""quality-note"">[质评合格 省内参考]</div>
        </div>

        <div class=""patient-info"">
            <div class=""patient-info-row-3"">
                <div class=""patient-info-item"">
                    <span class=""patient-info-label"">患者ID：</span>
                    <span class=""patient-info-value"">{patientId}</span>
                </div>
                <div class=""patient-info-item"">
                    <span class=""patient-info-label"">患者姓名：</span>
                    <span class=""patient-info-value"">{patientName}</span>
                </div>
                <div class=""patient-info-item"">
                    <span class=""patient-info-label"">科室：</span>
                    <span class=""patient-info-value"">{department}</span>
                </div>
            </div>
            <div class=""patient-info-row"">
                <div class=""patient-info-row-item"">
                    <span class=""patient-info-label"">主治医师：</span>
                    <span class=""patient-info-value"">{doctorName}</span>
                </div>
                <div class=""patient-info-row-item"">
                    <span class=""patient-info-label"">临床诊断：</span>
                    <span class=""patient-info-value"">{clinicalDiagnosis}</span>
                </div>
                <div class=""patient-info-row-item"">
                    <span class=""patient-info-label"">报告时间：</span>
                    <span class=""patient-info-value"">{reportTime}</span>
                </div>
            </div>
        </div>

        <table class=""test-results-table"">
            <thead>
                <tr>
                    <th class=""code-column"">序号</th>
                    <th class=""code-column"">代码</th>
                    <th class=""name-column"">项目名称</th>
                    <th class=""result-column"">结果</th>
                    <th class=""unit-column"">单位</th>
                    <th class=""range-column"">参考值</th>
                </tr>
            </thead>
            <tbody>");

            // 生成结果表格
            int index = 1;
            foreach (var result in categoryResults)
            {
                var (valueClass, arrow) = GetResultStatus(result);
                var range = GetReferenceRange(result.Project);
                var resultValue = result.ResultValue ?? "";
                var unit = result.Unit ?? result.Project?.Unit ?? "";
                var projectName = result.Project?.Name ?? "";
                var projectCode = result.Project?.Code ?? "";
                
                // 如果异常，在结果值中显示箭头，参考值保持黑色
                var resultDisplay = resultValue;
                if (!string.IsNullOrEmpty(arrow))
                {
                    resultDisplay = $"{resultValue} {arrow}";
                }

                contentBuilder.Append($@"
                <tr>
                    <td>{index}</td>
                    <td>{projectCode}</td>
                    <td class=""name-column"">{projectName}</td>
                    <td class=""{valueClass}"">{resultDisplay}</td>
                    <td>{unit}</td>
                    <td>{range}</td>
                </tr>");
                index++;
            }

            // 直接从User表中获取检验医师信息（角色为"检验医师"的用户）
            var tester = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.Role != null && u.Role.Name == "检验医师" && u.IsActive)
                .FirstOrDefaultAsync();
            string testerName = tester?.RealName ?? "";
            
            // 直接从User表中获取审核者信息（角色为"审核员"的用户）
            var reviewer = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.Role != null && u.Role.Name == "审核员" && u.IsActive)
                .FirstOrDefaultAsync();
            string reviewerName = reviewer?.RealName ?? "";

            // 生成页脚
            contentBuilder.Append($@"
            </tbody>
        </table>

        <div class=""footer"">
            <div class=""footer-row"">
                <div class=""footer-item"">检验时间：{collectionTime}</div>
                <div class=""footer-item"">报告时间：{reportTime}</div>
            </div>
            <div class=""footer-row"">
                <div class=""footer-item"">检验医师：{testerName}</div>
                <div class=""footer-item"">审核员：{reviewerName}</div>
            </div>
            <div class=""disclaimer"">此结果仅对本样本负责！</div>
        </div>
    </div>");
        }

        contentBuilder.Append(@"
</body>
</html>");

        return contentBuilder.ToString();
    }

    private (string className, string arrow) GetResultStatus(TestResult result)
    {
        // 判断结果值是否异常
        if (string.IsNullOrEmpty(result.ResultValue) || result.Project == null)
        {
            return ("", "");
        }

        // 尝试解析数值
        if (decimal.TryParse(result.ResultValue, out var value))
        {
            var project = result.Project;
            bool isHigh = false;
            bool isLow = false;

            // 检查是否超过正常范围
            if (project.MaxValue.HasValue && value > project.MaxValue.Value)
            {
                isHigh = true;
            }
            if (project.MinValue.HasValue && value < project.MinValue.Value)
            {
                isLow = true;
            }

            if (isHigh)
            {
                return ("abnormal", "⬆");
            }
            else if (isLow)
            {
                return ("abnormal", "⬇");
            }
        }
        else if (result.IsAbnormal || result.IsCritical)
        {
            // 非数值类型，使用ResultType判断
            if (result.ResultType == "偏高" || result.ResultType == "高")
            {
                return ("abnormal", "⬆");
            }
            else if (result.ResultType == "偏低" || result.ResultType == "低")
            {
                return ("abnormal", "⬇");
            }
        }

        return ("", "");
    }

    private string GetReferenceRange(Project? project)
    {
        if (project == null)
            return "-";
            
        if (project.MinValue.HasValue && project.MaxValue.HasValue)
        {
            return $"{project.MinValue}--{project.MaxValue}";
        }
        else if (project.MinValue.HasValue)
        {
            return $">{project.MinValue}";
        }
        else if (project.MaxValue.HasValue)
        {
            return $"<{project.MaxValue}";
        }
        return "-";
    }

    private string GetStatusText(TestResult result)
    {
        if (result.IsCritical) return "危急值";
        if (result.IsAbnormal) return "异常";
        return "正常";
    }
}

