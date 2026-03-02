# aspNetPG (.NET 10 + PostgreSQL)

模块化 ASP.NET Core（Controller 风格）后端模板，包含：
- 统一 PostgreSQL 配置（EF Core + Npgsql）
- 用户基础表（`app.users`）
- JWT 鉴权（注册、登录、获取当前用户）

## 模块结构

- `src/WebApi/Shared`：基础设施（数据库、鉴权、模块注册）
- `src/WebApi/Modules/Users`：用户模块（Domain / Application / Infrastructure / Api）

## 关键配置

`src/WebApi/appsettings.json`:

- `ConnectionStrings:DefaultConnection`
- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:SecretKey`
- `Jwt:ExpirationMinutes`

## API（Controllers）

- `POST /api/users/register`
- `POST /api/users/login`
- `GET /api/users/me`（需要 Bearer Token）
- `GET /health`

## 运行

```bash
dotnet restore src/WebApi/WebApi.csproj
dotnet run --project src/WebApi/WebApi.csproj
```

首次启动会自动执行迁移，创建 `app.users` 表。
