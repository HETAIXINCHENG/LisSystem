using Lis.Api.Data;
using Lis.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // 忽略循环引用，避免序列化错误
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        // 忽略空值
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        // 使用驼峰命名（camelCase）以匹配前端
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "LIS System API",
        Version = "v1",
        Description = "Laboratory Information System - RESTful Web API",
        Contact = new OpenApiContact
        {
            Name = "LIS Development Team"
        }
    });

    // JWT Authentication in Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Database Configuration
builder.Services.AddDbContext<LisDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!))
    };
});

builder.Services.AddAuthorization();

// Register Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISampleService, SampleService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IResultService, ResultService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IQualityControlService, QualityControlService>();
builder.Services.AddScoped<IReagentService, ReagentService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IEncryptionService, EncryptionService>();
builder.Services.AddScoped<ITestRequestService, TestRequestService>();
builder.Services.AddScoped<ISpecimenTypeService, SpecimenTypeService>();
builder.Services.AddScoped<ITestMethodService, TestMethodService>();
builder.Services.AddScoped<IAutoReviewRuleService, AutoReviewRuleService>();
builder.Services.AddScoped<IInstrumentMaintenanceService, InstrumentMaintenanceService>();
builder.Services.AddScoped<ISystemConfigService, SystemConfigService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "LIS System API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at root
    });
}
else
{
    // 只在生产环境使用 HTTPS 重定向
    app.UseHttpsRedirection();
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Database Migration and Seeding
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<LisDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        // Test database connection first
        logger.LogInformation("Testing database connection...");
        var canConnect = await dbContext.Database.CanConnectAsync();
        
        if (!canConnect)
        {
            logger.LogWarning("Cannot connect to database. Please check your connection string and ensure PostgreSQL is running.");
            logger.LogWarning("Connection string: {ConnectionString}", 
                builder.Configuration.GetConnectionString("DefaultConnection")?.Replace("Password=.*;", "Password=***;"));
        }
        else
        {
            logger.LogInformation("Database connection successful.");
            
            // Apply migrations
            logger.LogInformation("Applying database migrations...");
            dbContext.Database.Migrate();
            logger.LogInformation("Database migrations applied successfully.");
            
            // Seed initial data
            logger.LogInformation("Seeding initial data...");
            await DatabaseSeeder.SeedAsync(dbContext, logger);
            
            // 验证种子数据
            var projectsCount = await dbContext.Projects.CountAsync();
            var usersCount = await dbContext.Users.CountAsync();
            logger.LogInformation("Initial data seeded successfully. Projects: {ProjectsCount}, Users: {UsersCount}", projectsCount, usersCount);
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while setting up the database.");
        logger.LogError("Error details: {Message}", ex.Message);
        
        if (ex.InnerException != null)
        {
            logger.LogError("Inner exception: {InnerMessage}", ex.InnerException.Message);
        }
        
        // In development, show more details
        if (app.Environment.IsDevelopment())
        {
            logger.LogError("Stack trace: {StackTrace}", ex.StackTrace);
        }
    }
}

app.Run();

