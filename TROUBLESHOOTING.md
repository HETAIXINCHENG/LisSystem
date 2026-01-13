# LIS 系统故障排查指南

## 数据库连接错误

### 错误信息
```
An error occurred using the connection to database 'LisDb' on server 'tcp://localhost:5432'.
```

### 排查步骤

#### 1. 检查 PostgreSQL 服务是否运行

**Windows:**
```powershell
# 检查服务状态
Get-Service -Name postgresql*

# 启动服务
Start-Service -Name postgresql-x64-18  # 根据你的版本调整

# 或在服务管理器中查看
services.msc
```

**Linux:**
```bash
# 检查服务状态
sudo systemctl status postgresql

# 启动服务
sudo systemctl start postgresql

# 设置开机自启
sudo systemctl enable postgresql
```

**macOS:**
```bash
# 使用 Homebrew
brew services list
brew services start postgresql@18
```

#### 2. 测试数据库连接

使用 `psql` 命令行工具测试：

```bash
# Windows (如果已添加到 PATH)
psql -U postgres -h localhost -p 5432

# Linux/macOS
psql -U postgres -h localhost -p 5432
```

如果连接成功，会提示输入密码，然后进入 PostgreSQL 命令行。

**如果连接失败，检查：**
- PostgreSQL 是否安装
- 端口 5432 是否被占用
- 防火墙是否阻止连接

#### 3. 检查连接字符串配置

确认 `appsettings.json` 或 `appsettings.Development.json` 中的连接字符串正确：

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=LisDb;Username=postgres;Password=your_password"
  }
}
```

**常见问题：**
- ❌ `Password=postgres` - 如果这不是你的实际密码
- ❌ `Host=127.0.0.1` - 某些配置可能需要 `localhost`
- ❌ 端口号错误 - 默认是 5432

#### 4. 创建数据库（如果不存在）

如果 PostgreSQL 运行正常但数据库不存在：

```bash
# 连接到 PostgreSQL
psql -U postgres

# 创建数据库
CREATE DATABASE "LisDb";

# 授予权限（如果需要）
GRANT ALL PRIVILEGES ON DATABASE "LisDb" TO postgres;

# 退出
\q
```

#### 5. 检查 PostgreSQL 认证配置

编辑 PostgreSQL 配置文件 `pg_hba.conf`（通常在 PostgreSQL 安装目录的 `data` 文件夹）：

**Windows 示例路径：**
```
C:\Program Files\PostgreSQL\18\data\pg_hba.conf
```

**Linux 示例路径：**
```
/etc/postgresql/18/main/pg_hba.conf
```

确保有以下配置（允许本地连接）：
```
# IPv4 local connections:
host    all             all             127.0.0.1/32            scram-sha-256
host    all             all             localhost                scram-sha-256
```

修改后重启 PostgreSQL 服务。

#### 6. 重置 PostgreSQL 密码

如果忘记密码：

**Windows:**
1. 编辑 `pg_hba.conf`，将认证方式改为 `trust`：
   ```
   host    all             all             127.0.0.1/32            trust
   ```
2. 重启 PostgreSQL 服务
3. 连接并修改密码：
   ```sql
   psql -U postgres
   ALTER USER postgres WITH PASSWORD 'new_password';
   ```
4. 将 `pg_hba.conf` 改回 `scram-sha-256`
5. 重启服务

**Linux:**
```bash
sudo -u postgres psql
ALTER USER postgres WITH PASSWORD 'new_password';
\q
```

#### 7. 检查端口占用

**Windows:**
```powershell
netstat -ano | findstr :5432
```

**Linux/macOS:**
```bash
sudo lsof -i :5432
# 或
sudo netstat -tulpn | grep 5432
```

如果端口被其他程序占用，可以：
- 停止占用端口的程序
- 或修改 PostgreSQL 端口（需要同时修改连接字符串）

#### 8. 临时禁用数据库迁移（仅用于测试）

如果暂时无法连接数据库，可以注释掉 `Program.cs` 中的数据库迁移代码：

```csharp
// 临时注释掉，用于测试其他功能
/*
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<LisDbContext>();
    // ...
}
*/
```

**注意：** 这只是临时方案，最终仍需要正确配置数据库。

## 常见错误解决方案

### 错误 1: "password authentication failed"

**原因：** 用户名或密码错误

**解决：**
1. 确认 `appsettings.json` 中的密码正确
2. 使用 `psql` 测试连接
3. 重置密码（见步骤 6）

### 错误 2: "could not connect to server"

**原因：** PostgreSQL 服务未运行或无法访问

**解决：**
1. 启动 PostgreSQL 服务（见步骤 1）
2. 检查防火墙设置
3. 确认连接字符串中的 Host 和 Port 正确

### 错误 3: "database does not exist"

**原因：** 数据库 `LisDb` 不存在

**解决：**
1. 手动创建数据库（见步骤 4）
2. 或运行迁移自动创建：
   ```bash
   dotnet ef database update
   ```

### 错误 4: "relation does not exist"

**原因：** 数据库存在但表未创建

**解决：**
```bash
cd Lis.Api
dotnet ef database update
```

### 错误 5: "connection timeout"

**原因：** 网络问题或 PostgreSQL 响应慢

**解决：**
1. 检查网络连接
2. 在连接字符串中添加超时设置：
   ```json
   "DefaultConnection": "Host=localhost;Port=5432;Database=LisDb;Username=postgres;Password=password;Command Timeout=60;"
   ```

## 快速诊断脚本

### Windows PowerShell

```powershell
# 检查 PostgreSQL 服务
Get-Service -Name postgresql*

# 测试端口
Test-NetConnection -ComputerName localhost -Port 5432

# 检查连接字符串
$config = Get-Content "Lis.Api\appsettings.Development.json" | ConvertFrom-Json
Write-Host "Database: $($config.ConnectionStrings.DefaultConnection)"
```

### Linux/macOS Bash

```bash
# 检查 PostgreSQL 服务
sudo systemctl status postgresql

# 测试端口
nc -zv localhost 5432

# 测试连接
psql -U postgres -h localhost -p 5432 -c "SELECT version();"
```

## 获取帮助

如果以上步骤都无法解决问题，请检查：

1. **应用程序日志** - 查看详细的错误信息
2. **PostgreSQL 日志** - 通常在 `data/log` 目录
3. **Visual Studio 输出窗口** - 查看完整的异常堆栈

## 验证修复

修复后，运行以下命令验证：

```bash
# 1. 测试数据库连接
psql -U postgres -d LisDb -c "SELECT 1;"

# 2. 运行应用程序
cd Lis.Api
dotnet run

# 3. 检查 Swagger UI
# 打开浏览器访问: http://localhost:5000
```

如果应用程序成功启动并显示 Swagger UI，说明数据库连接正常。

