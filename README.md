# LIS 系统后台 API 模块

基于 ASP.NET Core 9.0 和 EF Core 9.0.10 构建的实验室信息系统（LIS）RESTful Web API。

## 功能特性

### ✅ 核心功能模块

1. **用户与权限管理**
   - 角色分级：管理员、检验医师、技术员、采样员、审核员、报告员
   - 细粒度权限控制（如：仅允许某人审核生化项目）
   - 操作日志审计（谁在何时修改了什么结果）

2. **样本全流程管理**
   - 样本登记（手工录入 / 扫描申请单 / 接口对接 HIS）
   - 自动生成唯一条形码/二维码（含患者ID、项目、采样时间）
   - 样本状态追踪：待采集 → 已采集 → 运输中 → 已接收 → 检测中 → 完成 → 已报告
   - 异常处理：溶血、脂血、量不足、标签脱落等标记

3. **检验项目与套餐管理**
   - 项目字典维护（名称、编码、单位、参考范围、危急值）
   - 支持按科室/病种设置检验套餐（如"术前八项"）
   - 参考范围支持：按性别、年龄、孕周动态匹配

4. **仪器接口与数据采集**
   - 支持主流检验设备通信协议（HL7、ASTM、自定义 TCP/IP）
   - 自动接收仪器原始结果（避免人工录入错误）
   - 异常结果自动标红/高亮（如超出线性范围）
   - 支持手动补录（无接口设备）

5. **结果审核与发布**
   - 多级审核机制（初审 → 复审 → 主任终审）
   - 危急值自动弹窗 + 强制处理流程（记录通知医生时间）
   - 结果修正留痕（旧值保留，不可覆盖）
   - 电子签名支持（符合《电子病历规范》）

6. **检验报告管理**
   - 报告模板自定义（PDF/HTML/打印格式）
   - 支持图文报告（如微生物药敏图、电泳图）
   - 多渠道发布：对接 HIS、患者自助机打印、微信/APP 推送
   - 历史报告对比（趋势图展示）

7. **质量控制（QC）模块**
   - Levey-Jennings 质控图自动生成
   - 支持多水平质控品管理
   - Westgard 多规则自动判断（1₂s、1₃s、2₂s 等）
   - 质控失败自动锁定项目，禁止发报告

8. **试剂与耗材管理**
   - 试剂批号、效期、库存预警
   - 开瓶有效期跟踪（如"开瓶后7天失效"）
   - 与检验项目绑定，自动扣减用量

9. **统计与报表**
   - 工作量统计（按项目、人员、时段）
   - 危急值发生率、TAT（样本周转时间）分析
   - ISO 15189 合规报表（人员能力评估、设备校准记录等）

## 技术栈

- **框架**: ASP.NET Core 9.0
- **ORM**: Entity Framework Core 9.0.10
- **数据库**: PostgreSQL 18
- **认证**: JWT Bearer Token
- **加密**: AES 加密 + BCrypt 密码哈希
- **API 文档**: Swagger/OpenAPI

## 项目结构

```
Lis.Api/
├── Controllers/          # API 控制器
│   ├── AuthController.cs
│   ├── UsersController.cs
│   ├── SamplesController.cs
│   ├── ProjectsController.cs
│   ├── ResultsController.cs
│   ├── ReportsController.cs
│   ├── QualityControlController.cs
│   ├── ReagentsController.cs
│   ├── StatisticsController.cs
│   └── AuditLogsController.cs
├── Models/               # 数据模型
│   ├── User.cs
│   ├── Role.cs
│   ├── Permission.cs
│   ├── Sample.cs
│   ├── Project.cs
│   ├── TestResult.cs
│   ├── Report.cs
│   ├── QualityControlData.cs
│   ├── Reagent.cs
│   └── ...
├── Services/             # 业务逻辑服务
│   ├── AuthService.cs
│   ├── UserService.cs
│   ├── SampleService.cs
│   ├── ProjectService.cs
│   ├── ResultService.cs
│   ├── ReportService.cs
│   ├── QualityControlService.cs
│   ├── ReagentService.cs
│   ├── StatisticsService.cs
│   ├── AuditLogService.cs
│   └── EncryptionService.cs
├── Data/                 # 数据访问层
│   └── LisDbContext.cs
├── DTOs/                 # 数据传输对象
│   ├── AuthDto.cs
│   ├── UserDto.cs
│   ├── SampleDto.cs
│   └── ...
├── Program.cs            # 应用程序入口
├── appsettings.json      # 配置文件
└── Lis.Api.csproj        # 项目文件
```

## 快速开始

### 前置要求

- .NET 9.0 SDK
- PostgreSQL 18
- Visual Studio 2022 或 VS Code

### 安装步骤

1. **克隆项目**
   ```bash
   git clone <repository-url>
   cd Lis
   ```

2. **配置数据库连接**
   
   编辑 `Lis.Api/appsettings.json`，修改数据库连接字符串：
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=LisDb;Username=postgres;Password=your_password"
     }
   }
   ```

3. **创建数据库**
   ```bash
   cd Lis.Api
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. **运行项目**
   ```bash
   dotnet run
   ```

5. **访问 Swagger UI**
   
   打开浏览器访问：`https://localhost:5001` 或 `http://localhost:5000`

## API 文档

### 认证

#### 登录
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "password123"
}
```

响应：
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### 样本管理

#### 创建样本
```http
POST /api/samples
Authorization: Bearer {token}
Content-Type: application/json

{
  "patientId": "P001",
  "patientName": "张三",
  "gender": "M",
  "department": "内科",
  "collectionTime": "2024-01-01T10:00:00Z"
}
```

#### 样本登记（包含项目）
```http
POST /api/samples/register
Authorization: Bearer {token}
Content-Type: application/json

{
  "patientId": "P001",
  "patientName": "张三",
  "projectIds": [1, 2, 3]
}
```

### 检验结果

#### 创建结果
```http
POST /api/results
Authorization: Bearer {token}
Content-Type: application/json

{
  "sampleId": 1,
  "projectId": 1,
  "resultValue": "5.5",
  "unit": "mmol/L",
  "testerId": 1
}
```

#### 审核结果
```http
POST /api/results/{id}/review/first
Authorization: Bearer {token}
```

### 报告管理

#### 生成报告
```http
POST /api/reports/generate
Authorization: Bearer {token}
Content-Type: application/json

{
  "sampleId": 1,
  "reportType": "PDF"
}
```

## 数据库模型

### 核心实体

- **User**: 用户表
- **Role**: 角色表
- **Permission**: 权限表
- **Sample**: 样本表
- **Project**: 检验项目表
- **TestResult**: 检验结果表
- **Report**: 报告表
- **QualityControlData**: 质控数据表
- **Reagent**: 试剂表
- **AuditLog**: 审计日志表

## 安全特性

- ✅ JWT Token 认证
- ✅ 基于角色的访问控制（RBAC）
- ✅ 细粒度权限控制
- ✅ 密码 BCrypt 哈希加密
- ✅ 敏感数据 AES 加密
- ✅ 操作日志审计

## 开发指南

### 添加新的 API 端点

1. 在 `Services/` 目录创建服务接口和实现
2. 在 `Controllers/` 目录创建控制器
3. 在 `DTOs/` 目录创建数据传输对象
4. 在 `Program.cs` 注册服务

### 数据库迁移

```bash
# 创建迁移
dotnet ef migrations add MigrationName

# 应用迁移
dotnet ef database update

# 回滚迁移
dotnet ef database update PreviousMigrationName
```

## 许可证

本项目仅供学习和研究使用。

## 联系方式

如有问题或建议，请联系开发团队。

