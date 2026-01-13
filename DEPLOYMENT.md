# LIS 系统部署指南

## 生产环境部署

### 前置要求

- .NET 9.0 Runtime
- PostgreSQL 18
- Linux/Windows Server
- Nginx (可选，用于反向代理)

### 1. 数据库准备

#### 创建数据库

```sql
CREATE DATABASE LisDb;
CREATE USER lisuser WITH PASSWORD 'your_secure_password';
GRANT ALL PRIVILEGES ON DATABASE LisDb TO lisuser;
```

#### 配置连接字符串

编辑 `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=your_db_host;Port=5432;Database=LisDb;Username=lisuser;Password=your_secure_password"
  },
  "JwtSettings": {
    "SecretKey": "YourProductionSecretKeyMustBeAtLeast32CharactersLongAndSecure!",
    "Issuer": "LisApi",
    "Audience": "LisClient",
    "ExpirationMinutes": 480
  },
  "Encryption": {
    "AESKey": "YourProduction32CharacterAESKey123456"
  }
}
```

### 2. 发布应用

#### 使用 dotnet CLI

```bash
cd Lis.Api
dotnet publish -c Release -o ./publish
```

#### 使用 Visual Studio

1. 右键项目 → 发布
2. 选择目标：文件夹
3. 配置：Release
4. 发布

### 3. Linux 部署

#### 安装 .NET Runtime

```bash
# Ubuntu/Debian
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 9.0

# 或使用包管理器
sudo apt-get update
sudo apt-get install -y dotnet-runtime-9.0
```

#### 运行应用

```bash
cd /path/to/publish
export ASPNETCORE_ENVIRONMENT=Production
export ASPNETCORE_URLS=http://localhost:5000
dotnet Lis.Api.dll
```

#### 使用 systemd 服务

创建服务文件 `/etc/systemd/system/lis-api.service`:

```ini
[Unit]
Description=LIS API Service
After=network.target

[Service]
Type=notify
ExecStart=/usr/bin/dotnet /var/www/lis-api/Lis.Api.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=lis-api
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://localhost:5000

[Install]
WantedBy=multi-user.target
```

启动服务：

```bash
sudo systemctl enable lis-api
sudo systemctl start lis-api
sudo systemctl status lis-api
```

### 4. Nginx 反向代理配置

编辑 `/etc/nginx/sites-available/lis-api`:

```nginx
server {
    listen 80;
    server_name your-domain.com;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

启用配置：

```bash
sudo ln -s /etc/nginx/sites-available/lis-api /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl reload nginx
```

### 5. HTTPS 配置（使用 Let's Encrypt）

```bash
sudo apt-get install certbot python3-certbot-nginx
sudo certbot --nginx -d your-domain.com
```

### 6. Windows 部署

#### 使用 IIS

1. 安装 ASP.NET Core Hosting Bundle
2. 在 IIS 中创建应用程序池（.NET CLR 版本：无托管代码）
3. 创建网站，指向发布目录
4. 配置应用程序池标识

#### 使用 Windows Service

使用 NSSM (Non-Sucking Service Manager):

```bash
nssm install LisApiService "C:\Program Files\dotnet\dotnet.exe"
nssm set LisApiService AppDirectory "C:\inetpub\lis-api"
nssm set LisApiService AppParameters "Lis.Api.dll"
nssm set LisApiService AppEnvironmentExtra ASPNETCORE_ENVIRONMENT=Production
nssm start LisApiService
```

### 7. 数据库迁移

在生产环境运行迁移：

```bash
cd Lis.Api
export ASPNETCORE_ENVIRONMENT=Production
dotnet ef database update
```

或使用迁移脚本：

```bash
dotnet ef migrations script -o migration.sql
psql -U lisuser -d LisDb -f migration.sql
```

### 8. 安全配置

#### 防火墙规则

```bash
# 允许 HTTP/HTTPS
sudo ufw allow 80/tcp
sudo ufw allow 443/tcp
```

#### 环境变量

敏感信息应使用环境变量：

```bash
export ConnectionStrings__DefaultConnection="Host=..."
export JwtSettings__SecretKey="..."
export Encryption__AESKey="..."
```

### 9. 监控和日志

#### 日志配置

在 `appsettings.Production.json` 中配置：

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    },
    "File": {
      "Path": "/var/log/lis-api/app.log",
      "RollingInterval": "Day"
    }
  }
}
```

#### 健康检查

访问 `/health` 端点检查应用状态。

### 10. 备份策略

#### 数据库备份

```bash
# 每日备份脚本
#!/bin/bash
DATE=$(date +%Y%m%d_%H%M%S)
pg_dump -U lisuser LisDb > /backup/lisdb_$DATE.sql
```

#### 应用备份

定期备份发布目录和配置文件。

### 11. 性能优化

- 启用响应压缩
- 配置缓存策略
- 使用 CDN 加速静态资源
- 数据库连接池优化
- 启用 HTTP/2

### 12. 故障排查

#### 查看日志

```bash
# systemd 日志
sudo journalctl -u lis-api -f

# Nginx 日志
sudo tail -f /var/log/nginx/error.log

# 应用日志
tail -f /var/log/lis-api/app.log
```

#### 常见问题

1. **数据库连接失败**
   - 检查连接字符串
   - 验证防火墙规则
   - 确认数据库服务运行

2. **JWT Token 无效**
   - 检查 SecretKey 配置
   - 验证 Token 是否过期

3. **权限不足**
   - 检查用户角色和权限配置
   - 验证 JWT Claims

## Docker 部署（可选）

### Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Lis.Api/Lis.Api.csproj", "Lis.Api/"]
RUN dotnet restore "Lis.Api/Lis.Api.csproj"
COPY . .
WORKDIR "/src/Lis.Api"
RUN dotnet build "Lis.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Lis.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Lis.Api.dll"]
```

### docker-compose.yml

```yaml
version: '3.8'

services:
  api:
    build: .
    ports:
      - "5000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Host=db;Port=5432;Database=LisDb;Username=lisuser;Password=password
    depends_on:
      - db

  db:
    image: postgres:18
    environment:
      - POSTGRES_DB=LisDb
      - POSTGRES_USER=lisuser
      - POSTGRES_PASSWORD=password
    volumes:
      - postgres_data:/var/lib/postgresql/data

volumes:
  postgres_data:
```

### 运行

```bash
docker-compose up -d
```

