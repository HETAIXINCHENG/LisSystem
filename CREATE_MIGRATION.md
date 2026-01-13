# 创建数据库迁移 - 详细步骤

## 问题：No project was found

这个错误表示当前工作目录不在项目文件夹中，或者找不到 `.csproj` 文件。

## 解决方案

### 方法 1：切换到项目目录（推荐）

```powershell
# 1. 切换到项目目录
cd E:\Lis\Lis.Api

# 2. 确认当前目录有 .csproj 文件
dir Lis.Api.csproj

# 3. 创建迁移
dotnet ef migrations add InitialCreate

# 4. 应用迁移
dotnet ef database update
```

### 方法 2：使用 --project 选项

如果当前在解决方案根目录（`E:\Lis`）：

```powershell
# 从解决方案根目录执行
dotnet ef migrations add InitialCreate --project Lis.Api

# 应用迁移
dotnet ef database update --project Lis.Api
```

### 方法 3：使用完整路径

```powershell
dotnet ef migrations add InitialCreate --project E:\Lis\Lis.Api\Lis.Api.csproj
dotnet ef database update --project E:\Lis\Lis.Api\Lis.Api.csproj
```

### 方法 4：在 Visual Studio Package Manager Console 中

如果使用 Visual Studio 的 Package Manager Console：

```powershell
# 1. 确保默认项目设置为 Lis.Api
# 在 Package Manager Console 顶部，选择默认项目为 "Lis.Api"

# 2. 执行命令（不需要 cd）
Add-Migration InitialCreate
Update-Database
```

**注意：** Package Manager Console 会自动识别项目，不需要 `cd` 命令。

## 完整步骤示例

### 在 PowerShell 中：

```powershell
# 步骤 1: 进入项目目录
cd E:\Lis\Lis.Api

# 步骤 2: 验证 dotnet ef 工具已安装
dotnet ef --version

# 步骤 3: 创建迁移
dotnet ef migrations add InitialCreate

# 步骤 4: 查看生成的迁移文件（可选）
dir Migrations

# 步骤 5: 应用迁移到数据库
dotnet ef database update

# 步骤 6: 验证数据库（可选）
# 使用 psql 或其他工具查看数据库表
```

### 在 Visual Studio 中：

1. 打开解决方案 `Lis.sln`
2. 确保 `Lis.Api` 项目已加载
3. 打开 **Package Manager Console**：
   - 工具 → NuGet 包管理器 → 程序包管理器控制台
4. 在控制台顶部，选择默认项目为 **Lis.Api**
5. 执行：
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```

## 验证迁移

迁移成功后，你应该看到：

1. **Migrations 文件夹** 在 `Lis.Api` 目录中，包含：
   - `{时间戳}_InitialCreate.cs`
   - `{时间戳}_InitialCreate.Designer.cs`
   - `LisDbContextModelSnapshot.cs`

2. **数据库表已创建**，可以使用以下命令验证：
   ```powershell
   psql -U postgres -d LisDb -c "\dt"
   ```

3. **应用程序日志**显示：
   ```
   Database migrations applied successfully.
   Initial data seeded successfully.
   ```

## 常见问题

### Q: 仍然提示 "No project was found"

**检查清单：**
- 确认当前目录有 `Lis.Api.csproj` 文件
- 确认项目文件名称正确
- 尝试使用完整路径：`--project E:\Lis\Lis.Api\Lis.Api.csproj`

### Q: 提示 "dotnet ef" 命令不存在

**解决：**
```powershell
# 安装工具
dotnet tool install --global dotnet-ef

# 如果安装失败，使用本地工具
cd Lis.Api
dotnet new tool-manifest
dotnet tool install dotnet-ef
dotnet tool run ef migrations add InitialCreate
```

### Q: 迁移文件已存在

如果之前已经创建过迁移：

```powershell
# 查看现有迁移
dotnet ef migrations list

# 如果需要删除最后一次迁移（未应用到数据库）
dotnet ef migrations remove

# 然后重新创建
dotnet ef migrations add InitialCreate
```

## 快速命令参考

```powershell
# 进入项目目录
cd E:\Lis\Lis.Api

# 创建迁移
dotnet ef migrations add InitialCreate

# 应用迁移
dotnet ef database update

# 查看迁移列表
dotnet ef migrations list

# 删除最后一次迁移（未应用）
dotnet ef migrations remove

# 生成 SQL 脚本
dotnet ef migrations script -o migration.sql
```

