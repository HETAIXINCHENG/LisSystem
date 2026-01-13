# LIS 系统数据库设置指南（Code First）

本文档详细介绍如何使用 Entity Framework Core Code First 方式创建和管理数据库。

## 前置要求

1. 已安装 .NET 9.0 SDK
2. PostgreSQL 18 已安装并运行
3. 已完成数据库连接字符串配置

## 步骤 1: 安装 EF Core 工具

### 方式一：全局安装（推荐）

```bash
dotnet tool install --global dotnet-ef
```

### 方式二：仅在当前项目使用

```bash
dotnet tool install dotnet-ef --tool-path ./tools
```

### 验证安装

```bash
dotnet ef --version
```

应该看到类似输出：`Entity Framework Core .NET Command-line Tools 9.0.10`

## 步骤 2: 配置数据库连接字符串

编辑 `appsettings.json` 或 `appsettings.Development.json`：

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=LisDb;Username=postgres;Password=your_password"
  }
}
```

### 连接字符串参数说明

- `Host`: PostgreSQL 服务器地址（localhost 或 IP）
- `Port`: 端口号（默认 5432）
- `Database`: 数据库名称（会自动创建）
- `Username`: 数据库用户名
- `Password`: 数据库密码

### 可选参数

```json
"DefaultConnection": "Host=localhost;Port=5432;Database=LisDb;Username=postgres;Password=password;Pooling=true;Minimum Pool Size=0;Maximum Pool Size=100;Connection Lifetime=0;"
```

## 步骤 3: 创建初始迁移

在项目根目录（`Lis.Api` 文件夹）执行：

```bash
cd Lis.Api
dotnet ef migrations add InitialCreate
```

### 命令说明

- `migrations add`: 创建新的迁移
- `InitialCreate`: 迁移名称（可以自定义，如 `AddUsersTable`, `AddSamplesModule` 等）

### 执行结果

命令执行后会：
1. 在项目根目录创建 `Migrations` 文件夹
2. 生成迁移文件，包括：
   - `{时间戳}_InitialCreate.cs` - 迁移代码
   - `{时间戳}_InitialCreate.Designer.cs` - 迁移元数据
   - `LisDbContextModelSnapshot.cs` - 当前模型快照

## 步骤 4: 应用迁移到数据库

### 方式一：使用 dotnet ef（开发环境）

```bash
dotnet ef database update
```

这会：
1. 自动创建数据库（如果不存在）
2. 应用所有待执行的迁移
3. 运行种子数据（在 Program.cs 中配置）

### 方式二：生成 SQL 脚本（生产环境）

```bash
# 生成完整迁移脚本
dotnet ef migrations script -o migration.sql

# 从指定迁移生成脚本
dotnet ef migrations script InitialCreate -o migration.sql

# 生成增量脚本（从上次迁移到当前）
dotnet ef migrations script PreviousMigrationName -o incremental_migration.sql
```

然后在 PostgreSQL 中执行：

```bash
psql -U postgres -d LisDb -f migration.sql
```

或使用 pgAdmin 执行 SQL 文件。

## 步骤 5: 验证数据库

### 使用 psql 命令行

```bash
psql -U postgres -d LisDb

# 查看所有表
\dt

# 查看表结构
\d "Users"
\d "Samples"
\d "Projects"

# 查看种子数据
SELECT * FROM "Roles";
SELECT * FROM "Users" WHERE "Username" = 'admin';

# 退出
\q
```

### 使用 pgAdmin

1. 打开 pgAdmin
2. 连接到 PostgreSQL 服务器
3. 展开数据库 `LisDb`
4. 展开 `Schemas` → `public` → `Tables`
5. 查看所有创建的表

## 常见操作

### 创建新的迁移

当你修改了模型后（添加/删除/修改实体类）：

```bash
# 1. 创建新迁移
dotnet ef migrations add AddNewTable

# 2. 检查迁移代码（可选）
# 打开 Migrations/{时间戳}_AddNewTable.cs 查看变更

# 3. 应用迁移
dotnet ef database update
```

### 回滚迁移

```bash
# 回滚到上一个迁移
dotnet ef database update PreviousMigrationName

# 回滚所有迁移（删除数据库）
dotnet ef database update 0
```

### 删除迁移

如果迁移还未应用到数据库：

```bash
# 删除最后一次迁移
dotnet ef migrations remove
```

### 查看迁移历史

```bash
# 列出所有迁移
dotnet ef migrations list

# 查看当前数据库状态
dotnet ef database update --verbose
```

### 生成 SQL 脚本预览

不实际应用，只查看将要执行的 SQL：

```bash
dotnet ef migrations script --idempotent
```

## 步骤 6: 运行应用程序

```bash
dotnet run
```

首次运行时会：
1. 检查数据库迁移状态
2. 自动应用待执行的迁移
3. 运行种子数据（创建初始角色和用户）

## 开发流程示例

### 场景 1: 添加新实体

假设要添加一个新表 `Equipment`（设备表）：

1. **创建模型类**

```csharp
// Models/Equipment.cs
[Table("Equipments")]
public class Equipment
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

2. **在 DbContext 中添加 DbSet**

```csharp
// Data/LisDbContext.cs
public DbSet<Equipment> Equipments { get; set; }
```

3. **创建迁移**

```bash
dotnet ef migrations add AddEquipmentTable
```

4. **应用迁移**

```bash
dotnet ef database update
```

### 场景 2: 修改现有表

假设要在 `Users` 表中添加新字段 `EmployeeCode`：

1. **修改模型**

```csharp
// Models/User.cs
[MaxLength(50)]
public string? EmployeeCode { get; set; }
```

2. **创建迁移**

```bash
dotnet ef migrations add AddEmployeeCodeToUsers
```

3. **应用迁移**

```bash
dotnet ef database update
```

### 场景 3: 删除表或字段

1. **删除模型属性或类**
2. **创建迁移**

```bash
dotnet ef migrations add RemoveOldTable
```

3. **检查迁移文件**，确认删除操作正确
4. **应用迁移**

```bash
dotnet ef database update
```

## 生产环境部署

### 方案一：使用迁移脚本（推荐）

```bash
# 1. 生成迁移脚本
dotnet ef migrations script -o production_migration.sql

# 2. 在生产服务器上执行
psql -U postgres -d LisDb -f production_migration.sql
```

### 方案二：使用应用程序自动迁移（需谨慎）

在 `Program.cs` 中已有自动迁移代码：

```csharp
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<LisDbContext>();
    dbContext.Database.Migrate(); // 自动应用迁移
}
```

**注意**：生产环境建议使用迁移脚本，以便：
- 审查 SQL 语句
- 在应用更新前备份数据库
- 更好地控制执行时机

## 种子数据

种子数据在 `Data/DatabaseSeeder.cs` 中定义，首次运行应用时自动执行：

- 创建 6 个默认角色
- 创建 4 个权限示例
- 创建默认管理员用户（用户名：`admin`，密码：`Admin123!`）

### 手动运行种子数据

```csharp
using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<LisDbContext>();
await DatabaseSeeder.SeedAsync(dbContext);
```

## 故障排查

### 问题 1: 找不到 dotnet ef 命令

**解决方案：**
```bash
dotnet tool install --global dotnet-ef
dotnet tool update --global dotnet-ef
```

### 问题 2: 连接数据库失败

**检查清单：**
- PostgreSQL 服务是否运行
- 连接字符串是否正确
- 用户名密码是否正确
- 端口号是否正确
- 防火墙是否阻止连接

**测试连接：**
```bash
psql -U postgres -h localhost -p 5432
```

### 问题 3: 迁移冲突

如果多人开发导致迁移冲突：

```bash
# 1. 查看待应用的迁移
dotnet ef migrations list

# 2. 拉取最新迁移
git pull

# 3. 重新创建迁移（如果需要）
dotnet ef migrations add YourMigrationName --force

# 4. 应用所有迁移
dotnet ef database update
```

### 问题 4: 数据库已存在但模型不匹配

```bash
# 方案 1: 删除数据库重新创建（仅开发环境）
dotnet ef database drop --force
dotnet ef database update

# 方案 2: 手动同步（生产环境）
# 生成 SQL 脚本并手动执行
dotnet ef migrations script --idempotent -o sync.sql
```

## 最佳实践

1. **迁移命名规范**
   - 使用描述性名称：`AddUsersTable`, `UpdateSampleStatusEnum`
   - 避免使用日期：`Migration20240115` ❌

2. **定期提交迁移**
   - 每次迁移都提交到版本控制
   - 迁移文件是代码的一部分

3. **生产环境策略**
   - 始终在生产前测试迁移
   - 备份数据库后再应用迁移
   - 使用 SQL 脚本而非自动迁移

4. **团队协作**
   - 定期同步迁移文件
   - 避免修改已应用的迁移
   - 冲突时沟通解决

## 常用命令速查

```bash
# 安装工具
dotnet tool install --global dotnet-ef

# 创建迁移
dotnet ef migrations add MigrationName

# 应用迁移
dotnet ef database update

# 回滚迁移
dotnet ef database update PreviousMigrationName

# 删除迁移（未应用）
dotnet ef migrations remove

# 查看迁移列表
dotnet ef migrations list

# 生成 SQL 脚本
dotnet ef migrations script -o script.sql

# 删除数据库
dotnet ef database drop

# 查看详细信息
dotnet ef database update --verbose
```

## 下一步

数据库创建完成后，可以：
1. 使用 Swagger UI 测试 API：`http://localhost:5000`
2. 查看 API 文档：`API_EXAMPLES.md`
3. 查看部署指南：`DEPLOYMENT.md`

