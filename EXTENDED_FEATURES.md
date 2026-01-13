# LIS 系统扩展功能说明

## 新增功能概述

本次扩展为 LIS 系统增加了以下核心功能模块：

### 1. 检验申请单管理 (TestRequests)
- 管理检验申请单的创建、审批、取消
- 支持多项目申请
- 关联患者信息、临床诊断等

### 2. 标本类型管理 (SpecimenTypes)
- 管理标本类型（全血、血清、血浆、尿液、粪便等）
- 配置标本保存条件和采集说明

### 3. 检验方法管理 (TestMethods)
- 管理检验方法（酶法、免疫比浊法、PCR等）
- 为检验项目分配检验方法

### 4. 自动审核规则 (AutoReviewRules)
- 配置自动审核规则
- 支持数值范围、危急值、Delta检查等规则类型
- 自动审核检验结果

### 5. 报告模板管理 (ReportTemplates)
- 管理报告模板（PDF、HTML、Word等）
- 支持设置默认模板
- 模板内容管理

### 6. 仪器维护管理 (InstrumentMaintenances)
- 记录仪器维护历史
- 管理维护计划和提醒
- 维护费用和厂商管理

### 7. 标本流转跟踪 (SampleTracking)
- 跟踪标本的完整流转过程
- 记录每个操作的时间、人员、位置

### 8. 系统配置 (SystemConfigs)
- 系统参数配置管理
- 支持键值对配置

## 新增数据表

### 1. TestRequests (检验申请单)
- 申请单号、患者信息、申请医生
- 标本类型、申请时间、状态
- 临床诊断、临床症状

### 2. TestRequestProjects (申请单项目关联)
- 申请单与检验项目的多对多关系
- 支持加急标记

### 3. SpecimenTypes (标本类型)
- 编码、名称、类别
- 保存温度、保存时间
- 采集说明、保存说明

### 4. TestMethods (检验方法)
- 编码、名称、类别
- 原理、描述

### 5. ProjectMethods (项目方法关联)
- 项目与检验方法的关联
- 默认方法标记

### 6. AutoReviewRules (自动审核规则)
- 规则名称、类型、表达式
- 适用项目、动作、优先级
- 启用/禁用状态

### 7. ReportTemplates (报告模板)
- 模板名称、类型、类别
- 模板内容、文件路径
- 默认模板标记

### 8. InstrumentMaintenances (仪器维护)
- 维护类型、日期
- 维护人员、厂商、费用
- 维护状态

### 9. SampleTrackings (标本流转跟踪)
- 操作类型、状态变更
- 操作人员、时间、位置
- 设备信息

### 10. SystemConfigs (系统配置)
- 配置键、值、类别
- 值类型、系统配置标记

## 数据库迁移

### 创建迁移

```powershell
# 进入项目目录
cd E:\LisSystem\Lis\Lis.Api

# 创建迁移
dotnet ef migrations add ExtendedFeatures

# 应用迁移
dotnet ef database update
```

### 迁移内容

迁移将创建以下表：
- TestRequests
- TestRequestProjects
- SpecimenTypes
- TestMethods
- ProjectMethods
- AutoReviewRules
- ReportTemplates
- InstrumentMaintenances
- SampleTrackings
- SystemConfigs

同时会更新以下表：
- Samples (添加 TestRequestId, SpecimenTypeId)
- Reports (添加 TemplateId)

## 新增 API 接口

### 检验申请单
- `GET /api/testrequests` - 获取所有申请单
- `GET /api/testrequests/{id}` - 获取申请单详情
- `POST /api/testrequests` - 创建申请单
- `PUT /api/testrequests/{id}` - 更新申请单
- `DELETE /api/testrequests/{id}` - 删除申请单
- `POST /api/testrequests/{id}/approve` - 批准申请单
- `POST /api/testrequests/{id}/cancel` - 取消申请单

### 标本类型
- `GET /api/specimentypes` - 获取所有标本类型
- `GET /api/specimentypes/{id}` - 获取标本类型详情
- `POST /api/specimentypes` - 创建标本类型
- `PUT /api/specimentypes/{id}` - 更新标本类型
- `DELETE /api/specimentypes/{id}` - 删除标本类型

### 检验方法
- `GET /api/testmethods` - 获取所有检验方法
- `GET /api/testmethods/{id}` - 获取检验方法详情
- `GET /api/testmethods/project/{projectId}` - 获取项目的检验方法
- `POST /api/testmethods` - 创建检验方法
- `PUT /api/testmethods/{id}` - 更新检验方法
- `DELETE /api/testmethods/{id}` - 删除检验方法
- `POST /api/testmethods/project/{projectId}/method/{methodId}` - 为项目分配方法

### 自动审核规则
- `GET /api/autoreviewrules` - 获取所有规则
- `GET /api/autoreviewrules/{id}` - 获取规则详情
- `GET /api/autoreviewrules/project/{projectId}` - 获取项目的规则
- `POST /api/autoreviewrules` - 创建规则
- `PUT /api/autoreviewrules/{id}` - 更新规则
- `DELETE /api/autoreviewrules/{id}` - 删除规则
- `POST /api/autoreviewrules/{id}/toggle` - 启用/禁用规则

### 报告模板
- `GET /api/reporttemplates` - 获取所有模板
- `GET /api/reporttemplates/{id}` - 获取模板详情
- `GET /api/reporttemplates/default/{templateType}` - 获取默认模板
- `POST /api/reporttemplates` - 创建模板
- `PUT /api/reporttemplates/{id}` - 更新模板
- `DELETE /api/reporttemplates/{id}` - 删除模板
- `POST /api/reporttemplates/{id}/set-default` - 设置默认模板

### 仪器维护
- `GET /api/instrumentmaintenances` - 获取所有维护记录
- `GET /api/instrumentmaintenances/{id}` - 获取维护记录详情
- `GET /api/instrumentmaintenances/instrument/{instrumentId}` - 获取仪器的维护记录
- `GET /api/instrumentmaintenances/upcoming` - 获取即将到期的维护
- `POST /api/instrumentmaintenances` - 创建维护记录
- `PUT /api/instrumentmaintenances/{id}` - 更新维护记录
- `DELETE /api/instrumentmaintenances/{id}` - 删除维护记录

### 系统配置
- `GET /api/systemconfigs` - 获取所有配置
- `GET /api/systemconfigs/{key}` - 获取配置值
- `POST /api/systemconfigs` - 创建或更新配置
- `DELETE /api/systemconfigs/{key}` - 删除配置

## 前端页面

### 新增页面
1. **检验申请单管理** (`/test-requests`)
   - 申请单列表、创建、编辑、审批

2. **标本类型管理** (`/specimen-types`)
   - 标本类型列表、创建、编辑

3. **检验方法管理** (`/test-methods`)
   - 检验方法列表、创建、编辑
   - 为项目分配方法

4. **自动审核规则** (`/auto-review-rules`)
   - 规则列表、创建、编辑
   - 启用/禁用规则

5. **报告模板管理** (`/report-templates`)
   - 模板列表、创建、编辑
   - 设置默认模板

6. **仪器维护管理** (`/instrument-maintenances`)
   - 维护记录列表、创建、编辑
   - 维护计划提醒

## 使用说明

### 1. 数据库迁移
首先需要创建并应用数据库迁移：

```powershell
cd E:\LisSystem\Lis\Lis.Api
dotnet ef migrations add ExtendedFeatures
dotnet ef database update
```

### 2. 启动后端
```powershell
cd E:\LisSystem\Lis\Lis.Api
dotnet run
```

### 3. 启动前端
```powershell
cd E:\LisSystem\LisApplication
npm run dev
```

### 4. 访问系统
- 前端：http://localhost:5173
- 后端 API：http://localhost:5000
- Swagger：http://localhost:5000/swagger

## 注意事项

1. **数据库迁移**：在应用迁移前，请备份现有数据库
2. **权限控制**：部分功能需要管理员权限
3. **数据关联**：删除数据前请检查关联关系
4. **自动审核**：自动审核规则需要正确配置表达式格式

## 后续扩展建议

1. **批量操作**：支持批量审核、批量发布等
2. **数据导入导出**：Excel导入导出功能
3. **工作流引擎**：更复杂的审核流程
4. **消息通知**：危急值、维护提醒等通知
5. **报表统计**：更丰富的统计分析功能

