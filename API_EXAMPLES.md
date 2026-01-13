# LIS API 使用示例

本文档提供了 LIS 系统 API 的详细使用示例。

## 认证

### 1. 用户登录

**请求：**
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin123!"
}
```

**响应：**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**使用 Token：**
在后续请求的 Header 中添加：
```
Authorization: Bearer {token}
```

## 用户管理

### 2. 获取所有用户（需要管理员权限）

```http
GET /api/users
Authorization: Bearer {token}
```

### 3. 创建用户

```http
POST /api/users
Authorization: Bearer {token}
Content-Type: application/json

{
  "username": "doctor1",
  "password": "Password123!",
  "realName": "李医生",
  "phone": "13800138000",
  "email": "doctor1@example.com",
  "roleId": 2
}
```

## 样本管理

### 4. 创建样本

```http
POST /api/samples
Authorization: Bearer {token}
Content-Type: application/json

{
  "patientId": "P001",
  "patientName": "张三",
  "gender": "M",
  "birthDate": "1980-01-01T00:00:00Z",
  "age": "44岁",
  "department": "内科",
  "bedNo": "101",
  "applicationNo": "APP001",
  "collectionTime": "2024-01-15T10:00:00Z",
  "collectorId": 1
}
```

### 5. 样本登记（包含检验项目）

```http
POST /api/samples/register
Authorization: Bearer {token}
Content-Type: application/json

{
  "patientId": "P001",
  "patientName": "张三",
  "gender": "M",
  "department": "内科",
  "collectionTime": "2024-01-15T10:00:00Z",
  "collectorId": 1,
  "projectIds": [1, 2, 3, 4]
}
```

### 6. 接收样本

```http
POST /api/samples/1/receive
Authorization: Bearer {token}
Content-Type: application/json

{
  "receiverId": 2
}
```

### 7. 更新样本状态

```http
PATCH /api/samples/1/status
Authorization: Bearer {token}
Content-Type: application/json

{
  "status": 3
}
```

状态值：
- 0: 待采集
- 1: 已采集
- 2: 运输中
- 3: 已接收
- 4: 检测中
- 5: 完成
- 6: 已报告

## 检验项目管理

### 8. 获取所有检验项目

```http
GET /api/projects
Authorization: Bearer {token}
```

### 9. 创建检验项目

```http
POST /api/projects
Authorization: Bearer {token}
Content-Type: application/json

{
  "code": "GLU",
  "name": "血糖",
  "unit": "mmol/L",
  "dataType": "数值",
  "category": "生化",
  "minValue": 3.9,
  "maxValue": 6.1,
  "criticalLow": "2.2",
  "criticalHigh": "22.2"
}
```

### 10. 创建检验套餐

```http
POST /api/projects/packages
Authorization: Bearer {token}
Content-Type: application/json

{
  "code": "PREOP8",
  "name": "术前八项",
  "department": "外科",
  "diseaseType": "术前检查",
  "description": "术前常规检查项目",
  "projectIds": [1, 2, 3, 4, 5, 6, 7, 8]
}
```

### 11. 添加参考范围

```http
POST /api/projects/1/reference-ranges
Authorization: Bearer {token}
Content-Type: application/json

{
  "gender": "M",
  "minAge": 0,
  "maxAge": 18,
  "referenceLow": "3.5",
  "referenceHigh": "5.5",
  "description": "儿童参考范围"
}
```

## 检验结果

### 12. 创建检验结果

```http
POST /api/results
Authorization: Bearer {token}
Content-Type: application/json

{
  "sampleId": 1,
  "projectId": 1,
  "resultValue": "5.5",
  "unit": "mmol/L",
  "testerId": 2,
  "instrumentId": "INST001",
  "instrumentName": "全自动生化分析仪"
}
```

### 13. 更新检验结果（结果修正）

```http
PUT /api/results/1
Authorization: Bearer {token}
Content-Type: application/json

{
  "resultValue": "5.8",
  "unit": "mmol/L",
  "note": "复查结果",
  "reason": "仪器异常，手动复查"
}
```

### 14. 初审结果

```http
POST /api/results/1/review/first
Authorization: Bearer {token}
```

### 15. 复审结果

```http
POST /api/results/1/review/second
Authorization: Bearer {token}
```

### 16. 终审结果

```http
POST /api/results/1/review/final
Authorization: Bearer {token}
```

### 17. 发布结果

```http
POST /api/results/1/report
Authorization: Bearer {token}
```

### 18. 获取危急值列表

```http
GET /api/results/critical-values
Authorization: Bearer {token}
```

### 19. 处理危急值

```http
POST /api/results/critical-values/1/handle
Authorization: Bearer {token}
Content-Type: application/json

{
  "doctor": "王医生",
  "phone": "13800138000",
  "note": "已电话通知，医生确认收到"
}
```

## 报告管理

### 20. 生成报告

```http
POST /api/reports/generate
Authorization: Bearer {token}
Content-Type: application/json

{
  "sampleId": 1,
  "reportType": "PDF"
}
```

### 21. 发布报告

```http
POST /api/reports/1/publish
Authorization: Bearer {token}
```

### 22. 打印报告

```http
POST /api/reports/1/print
Authorization: Bearer {token}
Content-Type: application/json

{
  "location": "自助机"
}
```

## 质量控制

### 23. 添加质控数据

```http
POST /api/qualitycontrol/data
Authorization: Bearer {token}
Content-Type: application/json

{
  "projectId": 1,
  "controlLevel": "Level1",
  "controlLot": "LOT20240101",
  "resultValue": 5.2,
  "testDate": "2024-01-15T08:00:00Z",
  "instrumentId": "INST001",
  "testerId": 2
}
```

### 24. 评估质控数据

```http
POST /api/qualitycontrol/data/1/evaluate
Authorization: Bearer {token}
```

### 25. 获取质控规则

```http
GET /api/qualitycontrol/rules?projectId=1
Authorization: Bearer {token}
```

## 试剂管理

### 26. 创建试剂

```http
POST /api/reagents
Authorization: Bearer {token}
Content-Type: application/json

{
  "code": "R001",
  "name": "血糖试剂",
  "manufacturer": "XX公司",
  "lotNumber": "LOT20240101",
  "productionDate": "2024-01-01T00:00:00Z",
  "expiryDate": "2025-01-01T00:00:00Z",
  "openExpiryDays": 7,
  "quantity": 100,
  "unit": "ml",
  "minStock": 20
}
```

### 27. 使用试剂（自动扣减）

```http
POST /api/reagents/1/use
Authorization: Bearer {token}
Content-Type: application/json

{
  "projectId": 1,
  "quantity": 1
}
```

### 28. 获取库存不足的试剂

```http
GET /api/reagents/low-stock
Authorization: Bearer {token}
```

### 29. 获取已过期的试剂

```http
GET /api/reagents/expired
Authorization: Bearer {token}
```

## 统计报表

### 30. 获取工作量统计

```http
GET /api/statistics/workload?startDate=2024-01-01&endDate=2024-01-31&userId=2&projectId=1
Authorization: Bearer {token}
```

### 31. 获取危急值统计

```http
GET /api/statistics/critical-values?startDate=2024-01-01&endDate=2024-01-31
Authorization: Bearer {token}
```

### 32. 获取TAT统计

```http
GET /api/statistics/tat?startDate=2024-01-01&endDate=2024-01-31
Authorization: Bearer {token}
```

## 审计日志

### 33. 获取操作日志

```http
GET /api/auditlogs?startDate=2024-01-01&endDate=2024-01-31&userId=1&entityType=TestResult
Authorization: Bearer {token}
```

## 错误处理

API 返回标准 HTTP 状态码：

- `200 OK`: 请求成功
- `201 Created`: 资源创建成功
- `400 Bad Request`: 请求参数错误
- `401 Unauthorized`: 未认证或 Token 无效
- `403 Forbidden`: 无权限访问
- `404 Not Found`: 资源不存在
- `500 Internal Server Error`: 服务器内部错误

错误响应格式：
```json
{
  "message": "错误描述信息"
}
```

