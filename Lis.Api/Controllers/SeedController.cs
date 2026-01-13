using Lis.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "检验医师")]
public class SeedController : ControllerBase
{
    private readonly LisDbContext _context;
    private readonly ILogger<SeedController> _logger;

    public SeedController(LisDbContext context, ILogger<SeedController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 手动触发数据库种子数据初始化
    /// </summary>
    [HttpPost("init")]
    public async Task<IActionResult> InitializeData()
    {
        try
        {
            _logger.LogInformation("手动触发数据库种子数据初始化...");
            
            await DatabaseSeeder.SeedAsync(_context, _logger);
            
            var projectsCount = await _context.Projects.CountAsync();
            var usersCount = await _context.Users.CountAsync();
            var specimenTypesCount = await _context.SpecimenTypes.CountAsync();
            var testMethodsCount = await _context.TestMethods.CountAsync();
            
            return Ok(new
            {
                Success = true,
                Message = "数据库种子数据初始化成功",
                Data = new
                {
                    Projects = projectsCount,
                    Users = usersCount,
                    SpecimenTypes = specimenTypesCount,
                    TestMethods = testMethodsCount
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "数据库种子数据初始化失败");
            return StatusCode(500, new
            {
                Success = false,
                Message = "数据库种子数据初始化失败",
                Error = ex.Message
            });
        }
    }

    /// <summary>
    /// 获取当前数据统计
    /// </summary>
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        try
        {
            var stats = new
            {
                Projects = await _context.Projects.CountAsync(),
                Users = await _context.Users.CountAsync(),
                SpecimenTypes = await _context.SpecimenTypes.CountAsync(),
                TestMethods = await _context.TestMethods.CountAsync(),
                TestRequests = await _context.TestRequests.CountAsync(),
                Samples = await _context.Samples.CountAsync(),
                TestResults = await _context.TestResults.CountAsync(),
                Reagents = await _context.Reagents.CountAsync(),
                Instruments = await _context.Instruments.CountAsync()
            };

            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取数据统计失败");
            return StatusCode(500, new { Message = "获取数据统计失败", Error = ex.Message });
        }
    }
}

